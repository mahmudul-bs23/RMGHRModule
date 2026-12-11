using FleetHr.Api.Domain;
using FleetHr.Api.Infrastructure;
using FleetHr.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Controllers;

public sealed record CreateTemplateRequest(string Name, string SubjectEn, string BodyEn, string SubjectBn, string BodyBn);
public sealed record CreateRuleRequest(string Name, string TriggerType, string DocumentType, int DaysThreshold, Guid TemplateId, int Priority, int CooldownDays = 7, bool IsActive = true);

[ApiController]
[Route("api/hr")]
[Authorize(Roles = UserRoles.HrOfficer)]
public sealed class HrLettersController : ControllerBase
{
    private readonly FleetHrDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly RuleEngineService _ruleEngine;

    public HrLettersController(FleetHrDbContext db, ITenantContext tenantContext, RuleEngineService ruleEngine)
    {
        _db = db;
        _tenantContext = tenantContext;
        _ruleEngine = ruleEngine;
    }

    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates(CancellationToken cancellationToken)
    {
        return Ok(await _db.LetterTemplates.AsNoTracking().OrderBy(t => t.Name).ToListAsync(cancellationToken));
    }

    [HttpPost("templates")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateTemplateRequest request, CancellationToken cancellationToken)
    {
        var unknown = SafeTextTemplateRenderer.FindUnknownPlaceholders(request.SubjectEn)
            .Concat(SafeTextTemplateRenderer.FindUnknownPlaceholders(request.BodyEn))
            .Concat(SafeTextTemplateRenderer.FindUnknownPlaceholders(request.SubjectBn))
            .Concat(SafeTextTemplateRenderer.FindUnknownPlaceholders(request.BodyBn))
            .Distinct()
            .ToList();

        if (unknown.Count > 0)
        {
            return UnprocessableEntity(new ApiErrorResponse(
                "UNKNOWN_PLACEHOLDERS",
                "Template contains unsupported placeholders. Only allowlisted text placeholders are permitted.",
                unknown.Select(u => new ApiErrorDetail("template", $"Unsupported placeholder: {{{{{u}}}}}")).ToList(),
                HttpContext.TraceIdentifier));
        }

        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var template = new LetterTemplate
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = companyId,
            Name = request.Name.Trim(),
            SubjectEn = request.SubjectEn,
            BodyEn = request.BodyEn,
            SubjectBn = request.SubjectBn,
            BodyBn = request.BodyBn,
        };

        await _db.LetterTemplates.AddAsync(template, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return Created($"/api/hr/templates/{template.Id}", template);
    }

    [HttpGet("rules")]
    public async Task<IActionResult> GetRules(CancellationToken cancellationToken)
    {
        var rules = await _db.LetterRules
            .AsNoTracking()
            .Include(r => r.Template)
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        return Ok(rules);
    }

    [HttpPost("rules")]
    public async Task<IActionResult> CreateRule([FromBody] CreateRuleRequest request, CancellationToken cancellationToken)
    {
        if (request.TriggerType is not (RuleTriggerTypes.ExpiringSoon or RuleTriggerTypes.Expired))
        {
            return UnprocessableEntity(new ApiErrorResponse("INVALID_RULE", "TriggerType must be ExpiringSoon or Expired.", [new ApiErrorDetail("triggerType", "Invalid TriggerType.")], HttpContext.TraceIdentifier));
        }

        if (request.DocumentType is not (DocumentTypes.DriverLicence or DocumentTypes.TruckRegistration or DocumentTypes.TruckInsurance))
        {
            return UnprocessableEntity(new ApiErrorResponse("INVALID_RULE", "Invalid DocumentType.", [new ApiErrorDetail("documentType", "Invalid DocumentType.")], HttpContext.TraceIdentifier));
        }

        var templateExists = await _db.LetterTemplates.AnyAsync(t => t.Id == request.TemplateId, cancellationToken);
        if (!templateExists)
        {
            return NotFound(new ApiErrorResponse("TEMPLATE_NOT_FOUND", "Template not found for your company.", [], HttpContext.TraceIdentifier));
        }

        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var rule = new LetterRule
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = companyId,
            Name = request.Name.Trim(),
            TriggerType = request.TriggerType,
            DocumentType = request.DocumentType,
            DaysThreshold = Math.Max(0, request.DaysThreshold),
            TemplateId = request.TemplateId,
            Priority = Math.Max(1, request.Priority),
            CooldownDays = Math.Max(1, request.CooldownDays),
            IsActive = request.IsActive,
        };

        await _db.LetterRules.AddAsync(rule, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return Created($"/api/hr/rules/{rule.Id}", rule);
    }

    [HttpPost("rules/{id:guid}/dry-run")]
    public async Task<IActionResult> DryRunRule(Guid id, CancellationToken cancellationToken)
    {
        var rule = await _db.LetterRules.Include(r => r.Template).FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (rule?.Template is null)
        {
            return NotFound(new ApiErrorResponse("RULE_NOT_FOUND", "Rule not found for your company.", [], HttpContext.TraceIdentifier));
        }

        var previews = await EvaluateRuleAsync(rule, cancellationToken);
        return Ok(new
        {
            ruleId = rule.Id,
            ruleName = rule.Name,
            dryRun = true,
            totalMatched = previews.Count,
            wouldSendCount = previews.Count(p => !p.SuppressedByCooldown),
            suppressedCount = previews.Count(p => p.SuppressedByCooldown),
            previews,
        });
    }

    [HttpPost("rules/{id:guid}/dispatch")]
    public async Task<IActionResult> DispatchRule(Guid id, CancellationToken cancellationToken)
    {
        var rule = await _db.LetterRules.Include(r => r.Template).FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (rule?.Template is null)
        {
            return NotFound(new ApiErrorResponse("RULE_NOT_FOUND", "Rule not found for your company.", [], HttpContext.TraceIdentifier));
        }

        var previews = await EvaluateRuleAsync(rule, cancellationToken);
        var toSend = previews.Where(p => !p.SuppressedByCooldown).ToList();
        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var drivers = await _db.Drivers.AsNoTracking().ToDictionaryAsync(d => d.Id, cancellationToken);

        foreach (var item in toSend)
        {
            var email = drivers.TryGetValue(item.DriverId, out var drv) ? drv.Email : string.Empty;
            await _db.LetterOutbox.AddAsync(new LetterOutbox
            {
                Id = Guid.NewGuid(),
                ClientCompanyId = companyId,
                DriverId = item.DriverId,
                RuleId = rule.Id,
                DocumentType = item.DocumentType,
                Language = item.Language,
                RecipientEmail = email,
                RenderedSubject = item.Subject,
                RenderedBody = item.Body,
                Status = OutboxStatuses.Pending,
                MaxAttempts = 3,
            }, cancellationToken);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return Ok(new
        {
            ruleId = rule.Id,
            dryRun = false,
            queuedCount = toSend.Count,
            suppressedCount = previews.Count - toSend.Count,
        });
    }

    [HttpGet("outbox")]
    public async Task<IActionResult> GetOutbox(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.LetterOutbox.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status == status);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(o => o.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new { total, page, pageSize, items });
    }

    private async Task<List<RulePreviewItem>> EvaluateRuleAsync(LetterRule rule, CancellationToken cancellationToken)
    {
        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var company = await _db.ClientCompanies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId, cancellationToken);
        var companyName = company?.Name ?? "Acme Logistics";

        var drivers = await _db.Drivers.AsNoTracking().Where(d => d.IsActive).ToListAsync(cancellationToken);
        var assignments = await _db.Assignments.AsNoTracking().Include(a => a.Truck).Where(a => a.IsActive).ToListAsync(cancellationToken);
        var outbox = await _db.LetterOutbox.AsNoTracking().ToListAsync(cancellationToken);

        var candidates = new List<RuleEvaluationCandidate>();
        foreach (var driver in drivers)
        {
            var truck = assignments.FirstOrDefault(a => a.DriverId == driver.Id)?.Truck;
            DateOnly? expiryDate = rule.DocumentType switch
            {
                DocumentTypes.DriverLicence => driver.LicenceExpiryDate,
                DocumentTypes.TruckRegistration => truck?.RegistrationExpiryDate,
                DocumentTypes.TruckInsurance => truck?.InsuranceExpiryDate,
                _ => null,
            };

            if (expiryDate is null || !_ruleEngine.DoesRuleMatch(rule, expiryDate.Value))
            {
                continue;
            }

            candidates.Add(new RuleEvaluationCandidate(
                driver.Id,
                driver.FullName,
                driver.Email,
                driver.PreferredLanguage,
                rule.DocumentType,
                expiryDate.Value,
                truck?.RegistrationNumber,
                driver.LicenceNumber));
        }

        return candidates.Select(c =>
        {
            var suppressed = _ruleEngine.IsWithinCooldown(companyId, c.DriverId, rule.Id, rule.DocumentType, rule.CooldownDays, outbox);
            return _ruleEngine.RenderForDriver(rule, rule.Template!, c, companyName, suppressed);
        }).ToList();
    }
}
