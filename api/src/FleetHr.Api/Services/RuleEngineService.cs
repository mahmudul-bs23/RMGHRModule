using FleetHr.Api.Domain;

namespace FleetHr.Api.Services;

public sealed record RuleEvaluationCandidate(
    Guid DriverId,
    string DriverName,
    string DriverEmail,
    string PreferredLanguage,
    string DocumentType,
    DateOnly ExpiryDate,
    string? TruckRegistration,
    string? LicenceNumber);

public sealed record RulePreviewItem(
    Guid DriverId,
    string DriverName,
    string DocumentType,
    string Language,
    string Subject,
    string Body,
    bool SuppressedByCooldown,
    string Reason);

public sealed class RuleEngineService
{
    private readonly IDhakaClock _clock;

    public RuleEngineService(IDhakaClock clock)
    {
        _clock = clock;
    }

    public static LetterRule? SelectWinningRule(IEnumerable<LetterRule> matchingRules)
    {
        return matchingRules
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.CreatedAtUtc)
            .FirstOrDefault();
    }

    public bool DoesRuleMatch(LetterRule rule, DateOnly expiryDate)
    {
        if (!rule.IsActive)
        {
            return false;
        }

        var todayDhaka = _clock.TodayDhaka;
        if (string.Equals(rule.TriggerType, RuleTriggerTypes.Expired, StringComparison.Ordinal))
        {
            return expiryDate < todayDhaka;
        }

        if (string.Equals(rule.TriggerType, RuleTriggerTypes.ExpiringSoon, StringComparison.Ordinal))
        {
            var cutoff = todayDhaka.AddDays(rule.DaysThreshold);
            return expiryDate >= todayDhaka && expiryDate <= cutoff;
        }

        return false;
    }

    public bool IsWithinCooldown(
        Guid clientCompanyId,
        Guid driverId,
        Guid ruleId,
        string documentType,
        int cooldownDays,
        IEnumerable<LetterOutbox> existingOutbox)
    {
        var windowStartUtc = _clock.UtcNow.AddDays(-Math.Max(1, cooldownDays));
        return existingOutbox.Any(o =>
            o.ClientCompanyId == clientCompanyId &&
            o.DriverId == driverId &&
            o.RuleId == ruleId &&
            string.Equals(o.DocumentType, documentType, StringComparison.Ordinal) &&
            o.CreatedAtUtc >= windowStartUtc);
    }

    public RulePreviewItem RenderForDriver(
        LetterRule rule,
        LetterTemplate template,
        RuleEvaluationCandidate candidate,
        string clientCompanyName,
        bool suppressedByCooldown)
    {
        var isBangla = string.Equals(candidate.PreferredLanguage, "bn", StringComparison.OrdinalIgnoreCase);
        var language = isBangla ? "bn" : "en";
        var rawSubject = isBangla ? template.SubjectBn : template.SubjectEn;
        var rawBody = isBangla ? template.BodyBn : template.BodyEn;

        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["DriverName"] = candidate.DriverName,
            ["LicenceNumber"] = candidate.LicenceNumber ?? string.Empty,
            ["TruckRegistration"] = candidate.TruckRegistration ?? string.Empty,
            ["DocumentType"] = candidate.DocumentType,
            ["ExpiryDate"] = candidate.ExpiryDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            ["ClientCompanyName"] = clientCompanyName,
        };

        var subject = SafeTextTemplateRenderer.Render(rawSubject, values);
        var body = SafeTextTemplateRenderer.Render(rawBody, values);
        var reason = suppressedByCooldown
            ? $"Suppressed: within {rule.CooldownDays}-day cool-down for ({candidate.DriverId}, {rule.Id}, {candidate.DocumentType})."
            : "Ready to send.";

        return new RulePreviewItem(
            candidate.DriverId,
            candidate.DriverName,
            candidate.DocumentType,
            language,
            subject,
            body,
            suppressedByCooldown,
            reason);
    }
}
