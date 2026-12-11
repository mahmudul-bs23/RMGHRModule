using FleetHr.Api.Domain;
using FleetHr.Api.Infrastructure;
using FleetHr.Api.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.UnitTests;

public sealed class FakeDhakaClock : IDhakaClock
{
    public DateTime UtcNow { get; set; }
    public DateOnly TodayDhaka => ToDhakaDate(UtcNow);

    public DateOnly ToDhakaDate(DateTime utcDateTime)
    {
        return new DhakaClock().ToDhakaDate(utcDateTime);
    }
}

public sealed class FailingMailSender : IMailSender
{
    public int CallCount { get; private set; }

    public Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken)
    {
        CallCount++;
        throw new InvalidOperationException("SMTP connection timed out.");
    }
}

public sealed class ComplianceAndRuleUnitTests
{
    [Fact(DisplayName = "Assignment_Blocked_When_Document_Expired_Yesterday_DhakaTime")]
    public void AssignmentBlockedWhenDocumentExpiredYesterdayDhakaTime()
    {
        var clock = new FakeDhakaClock { UtcNow = new DateTime(2026, 12, 11, 6, 0, 0, DateTimeKind.Utc) };
        var sut = new ComplianceService(clock);
        var driver = new Driver { LicenceExpiryDate = new DateOnly(2026, 12, 10) };
        var truck = new Truck { RegistrationExpiryDate = new DateOnly(2026, 12, 20), InsuranceExpiryDate = new DateOnly(2026, 12, 20) };

        var issues = sut.EvaluateCompliance(driver, truck);

        issues.Should().ContainSingle(i => i.DocumentType == DocumentTypes.DriverLicence);
    }

    [Fact(DisplayName = "Assignment_Allowed_When_Document_Expires_Today_DhakaTime")]
    public void AssignmentAllowedWhenDocumentExpiresTodayDhakaTime()
    {
        // 2026-12-11 17:59:59 UTC == 2026-12-11 23:59:59 Asia/Dhaka (still today)
        var clock = new FakeDhakaClock { UtcNow = new DateTime(2026, 12, 11, 17, 59, 59, DateTimeKind.Utc) };
        var sut = new ComplianceService(clock);
        var driver = new Driver { LicenceExpiryDate = new DateOnly(2026, 12, 11) };
        var truck = new Truck { RegistrationExpiryDate = new DateOnly(2026, 12, 11), InsuranceExpiryDate = new DateOnly(2026, 12, 11) };

        var issues = sut.EvaluateCompliance(driver, truck);

        issues.Should().BeEmpty();
    }

    [Fact(DisplayName = "ExpiryCheck_Uses_Dhaka_Timezone_Across_Midnight_Boundary")]
    public void ExpiryCheckUsesDhakaTimezoneAcrossMidnightBoundary()
    {
        // 2026-12-11 18:30:00 UTC == 2026-12-12 00:30:00 Asia/Dhaka (next day in Dhaka!)
        var clock = new FakeDhakaClock { UtcNow = new DateTime(2026, 12, 11, 18, 30, 0, DateTimeKind.Utc) };
        var sut = new ComplianceService(clock);
        var driver = new Driver { LicenceExpiryDate = new DateOnly(2026, 12, 11) };
        var truck = new Truck { RegistrationExpiryDate = new DateOnly(2026, 12, 20), InsuranceExpiryDate = new DateOnly(2026, 12, 20) };

        var issues = sut.EvaluateCompliance(driver, truck);

        issues.Should().ContainSingle(i => i.DocumentType == DocumentTypes.DriverLicence);
    }

    [Fact(DisplayName = "LetterRule_HighestPriority_Wins_When_Multiple_Rules_Match")]
    public void LetterRuleHighestPriorityWinsWhenMultipleRulesMatch()
    {
        var rules = new[]
        {
            new LetterRule { Id = Guid.NewGuid(), Name = "Low", Priority = 10, IsActive = true, CreatedAtUtc = DateTime.UtcNow.AddDays(-5) },
            new LetterRule { Id = Guid.NewGuid(), Name = "High", Priority = 100, IsActive = true, CreatedAtUtc = DateTime.UtcNow },
            new LetterRule { Id = Guid.NewGuid(), Name = "Disabled", Priority = 200, IsActive = false, CreatedAtUtc = DateTime.UtcNow },
        };

        var winner = RuleEngineService.SelectWinningRule(rules);

        winner.Should().NotBeNull();
        winner!.Name.Should().Be("High");
    }

    [Fact(DisplayName = "LetterDispatch_Suppressed_Within_Cooldown_For_Same_Key")]
    public void LetterDispatchSuppressedWithinCooldownForSameKey()
    {
        var clock = new FakeDhakaClock { UtcNow = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc) };
        var sut = new RuleEngineService(clock);
        var companyId = Guid.NewGuid();
        var driverId = Guid.NewGuid();
        var ruleId = Guid.NewGuid();

        var existing = new[]
        {
            new LetterOutbox
            {
                ClientCompanyId = companyId,
                DriverId = driverId,
                RuleId = ruleId,
                DocumentType = DocumentTypes.DriverLicence,
                CreatedAtUtc = clock.UtcNow.AddDays(-3),
            },
        };

        var suppressed = sut.IsWithinCooldown(companyId, driverId, ruleId, DocumentTypes.DriverLicence, 7, existing);

        suppressed.Should().BeTrue();
    }

    [Fact(DisplayName = "LetterDispatch_Allowed_For_Different_DocumentType_During_Cooldown")]
    public void LetterDispatchAllowedForDifferentDocumentTypeDuringCooldown()
    {
        var clock = new FakeDhakaClock { UtcNow = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc) };
        var sut = new RuleEngineService(clock);
        var companyId = Guid.NewGuid();
        var driverId = Guid.NewGuid();
        var ruleId = Guid.NewGuid();

        var existing = new[]
        {
            new LetterOutbox
            {
                ClientCompanyId = companyId,
                DriverId = driverId,
                RuleId = ruleId,
                DocumentType = DocumentTypes.DriverLicence,
                CreatedAtUtc = clock.UtcNow.AddDays(-1),
            },
        };

        var suppressed = sut.IsWithinCooldown(companyId, driverId, ruleId, DocumentTypes.TruckInsurance, 7, existing);

        suppressed.Should().BeFalse();
    }

    [Fact(DisplayName = "LetterRender_Uses_Driver_PreferredLanguage_Bangla_Or_English")]
    public void LetterRenderUsesDriverPreferredLanguageBanglaOrEnglish()
    {
        var clock = new FakeDhakaClock { UtcNow = DateTime.UtcNow };
        var sut = new RuleEngineService(clock);
        var template = new LetterTemplate
        {
            SubjectEn = "Warning for {{DriverName}}",
            BodyEn = "English body for {{LicenceNumber}}",
            SubjectBn = "সতর্কীকরণ: {{DriverName}}",
            BodyBn = "বাংলা বার্তা: {{LicenceNumber}}",
        };
        var rule = new LetterRule { Id = Guid.NewGuid(), CooldownDays = 7 };
        var candidateBn = new RuleEvaluationCandidate(Guid.NewGuid(), "Rafiqul Islam", "r@example.com", "bn", DocumentTypes.DriverLicence, new DateOnly(2026, 12, 15), null, "DL-101");
        var candidateEn = candidateBn with { PreferredLanguage = "en" };

        var bnPreview = sut.RenderForDriver(rule, template, candidateBn, "Acme", false);
        var enPreview = sut.RenderForDriver(rule, template, candidateEn, "Acme", false);

        bnPreview.Language.Should().Be("bn");
        bnPreview.Subject.Should().Contain("সতর্কীকরণ: Rafiqul Islam");
        enPreview.Language.Should().Be("en");
        enPreview.Subject.Should().Be("Warning for Rafiqul Islam");
    }

    [Fact(DisplayName = "OutboxWorker_Retries_Failed_Mail_Up_To_MaxAttempts")]
    public async Task OutboxWorkerRetriesFailedMailUpToMaxAttempts()
    {
        var options = new DbContextOptionsBuilder<FleetHrDbContext>().UseSqlServer("Server=localhost\\SQLEXPRESS;Database=UnusedUnitDb;").Options;
        await using var db = new FleetHrDbContext(options, new StubTenantContext());
        var sender = new FailingMailSender();
        var clock = new FakeDhakaClock { UtcNow = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc) };
        var processor = new OutboxProcessor(db, sender, clock);

        var item = new LetterOutbox
        {
            Id = Guid.NewGuid(),
            RecipientEmail = "driver@example.com",
            RenderedSubject = "Test",
            RenderedBody = "Body",
            MaxAttempts = 3,
            Status = OutboxStatuses.Pending,
        };

        await processor.ProcessSingleAsync(item, clock.UtcNow, CancellationToken.None);
        item.Status.Should().Be(OutboxStatuses.RetryScheduled);
        item.AttemptCount.Should().Be(1);

        await processor.ProcessSingleAsync(item, clock.UtcNow.AddMinutes(1), CancellationToken.None);
        item.Status.Should().Be(OutboxStatuses.RetryScheduled);
        item.AttemptCount.Should().Be(2);

        await processor.ProcessSingleAsync(item, clock.UtcNow.AddMinutes(3), CancellationToken.None);
        item.Status.Should().Be(OutboxStatuses.Failed);
        item.AttemptCount.Should().Be(3);
        sender.CallCount.Should().Be(3);
    }

    [Fact(DisplayName = "TemplateRenderer_Treats_CodeLike_Input_As_PlainText_Never_Executes")]
    public void TemplateRendererTreatsCodeLikeInputAsPlainTextNeverExecutes()
    {
        var template = "Hello {{DriverName}}, literal code: @System.Diagnostics.Process.Start(\"calc\") ${7*7} <script>alert(1)</script>";
        var rendered = SafeTextTemplateRenderer.Render(template, new Dictionary<string, string> { ["DriverName"] = "Rafiqul" });

        rendered.Should().Contain("@System.Diagnostics.Process.Start(\"calc\")");
        rendered.Should().Contain("${7*7}");
        rendered.Should().Contain("<script>alert(1)</script>");
    }

    private sealed class StubTenantContext : ITenantContext
    {
        public Guid? ClientCompanyId => null;
        public Guid? UserId => null;
        public string? Role => null;
    }
}
