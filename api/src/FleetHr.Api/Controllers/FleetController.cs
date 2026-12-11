using FleetHr.Api.Domain;
using FleetHr.Api.Infrastructure;
using FleetHr.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Controllers;

public sealed record CreateTruckRequest(string RegistrationNumber, DateOnly RegistrationExpiryDate, DateOnly InsuranceExpiryDate);
public sealed record CreateDriverRequest(string FullName, string Email, string PreferredLanguage, string LicenceNumber, DateOnly LicenceExpiryDate);
public sealed record CreateAssignmentRequest(Guid TruckId, Guid DriverId);

[ApiController]
[Route("api/fleet")]
[Authorize(Roles = UserRoles.FleetManager)]
public sealed class FleetController : ControllerBase
{
    private readonly FleetHrDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ComplianceService _complianceService;

    public FleetController(FleetHrDbContext db, ITenantContext tenantContext, ComplianceService complianceService)
    {
        _db = db;
        _tenantContext = tenantContext;
        _complianceService = complianceService;
    }

    [HttpGet("trucks")]
    public async Task<IActionResult> GetTrucks(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Trucks.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(t => t.RegistrationNumber.Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(t => t.RegistrationNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("trucks/{id:guid}")]
    public async Task<IActionResult> GetTruckById(Guid id, CancellationToken cancellationToken)
    {
        var truck = await _db.Trucks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        return truck is null ? NotFound() : Ok(truck);
    }

    [HttpPost("trucks")]
    public async Task<IActionResult> CreateTruck([FromBody] CreateTruckRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RegistrationNumber))
        {
            return UnprocessableEntity(new ApiErrorResponse(
                "VALIDATION_ERROR",
                "Truck registration number is required.",
                [new ApiErrorDetail("registrationNumber", "RegistrationNumber is required.")],
                HttpContext.TraceIdentifier));
        }

        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var exists = await _db.Trucks.AnyAsync(t => t.RegistrationNumber == request.RegistrationNumber.Trim(), cancellationToken);
        if (exists)
        {
            return Conflict(new ApiErrorResponse("DUPLICATE_TRUCK", "A truck with this registration number already exists.", [], HttpContext.TraceIdentifier));
        }

        var truck = new Truck
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = companyId,
            RegistrationNumber = request.RegistrationNumber.Trim(),
            RegistrationExpiryDate = request.RegistrationExpiryDate,
            InsuranceExpiryDate = request.InsuranceExpiryDate,
        };

        await _db.Trucks.AddAsync(truck, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetTruckById), new { id = truck.Id }, truck);
    }

    [HttpGet("drivers")]
    public async Task<IActionResult> GetDrivers(
        [FromQuery] string? search = null,
        [FromQuery] string? language = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Drivers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d => d.FullName.Contains(term) || d.LicenceNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(language))
        {
            query = query.Where(d => d.PreferredLanguage == language);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(d => d.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("drivers/{id:guid}")]
    public async Task<IActionResult> GetDriverById(Guid id, CancellationToken cancellationToken)
    {
        var driver = await _db.Drivers.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        return driver is null ? NotFound() : Ok(driver);
    }

    [HttpPost("drivers")]
    public async Task<IActionResult> CreateDriver([FromBody] CreateDriverRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.LicenceNumber))
        {
            return UnprocessableEntity(new ApiErrorResponse(
                "VALIDATION_ERROR",
                "Driver full name, email, and licence number are required.",
                [],
                HttpContext.TraceIdentifier));
        }

        var lang = string.Equals(request.PreferredLanguage, "bn", StringComparison.OrdinalIgnoreCase) ? "bn" : "en";
        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();

        var driver = new Driver
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = companyId,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            PreferredLanguage = lang,
            LicenceNumber = request.LicenceNumber.Trim(),
            LicenceExpiryDate = request.LicenceExpiryDate,
        };

        await _db.Drivers.AddAsync(driver, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetDriverById), new { id = driver.Id }, driver);
    }

    [HttpGet("assignments")]
    public async Task<IActionResult> GetAssignments(CancellationToken cancellationToken)
    {
        var items = await _db.Assignments
            .AsNoTracking()
            .Include(a => a.Truck)
            .Include(a => a.Driver)
            .OrderByDescending(a => a.AssignedAtUtc)
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpPost("assignments")]
    public async Task<IActionResult> CreateAssignment([FromBody] CreateAssignmentRequest request, CancellationToken cancellationToken)
    {
        var truck = await _db.Trucks.FirstOrDefaultAsync(t => t.Id == request.TruckId, cancellationToken);
        var driver = await _db.Drivers.FirstOrDefaultAsync(d => d.Id == request.DriverId, cancellationToken);

        if (truck is null || driver is null)
        {
            return NotFound(new ApiErrorResponse("NOT_FOUND", "Truck or driver not found for your company.", [], HttpContext.TraceIdentifier));
        }

        var issues = _complianceService.EvaluateCompliance(driver, truck);
        if (issues.Count > 0)
        {
            return UnprocessableEntity(new ApiErrorResponse(
                "COMPLIANCE_EXPIRED",
                "Cannot assign: one or more required documents have expired in Dhaka time.",
                issues.Select(i => new ApiErrorDetail(i.FieldName, i.Message)).ToList(),
                HttpContext.TraceIdentifier));
        }

        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var assignment = new Assignment
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = companyId,
            TruckId = truck.Id,
            DriverId = driver.Id,
            IsActive = true,
        };

        await _db.Assignments.AddAsync(assignment, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return Created($"/api/fleet/assignments/{assignment.Id}", assignment);
    }

    [HttpGet("trips")]
    public async Task<IActionResult> GetTrips(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Trips.AsNoTracking().Include(t => t.Truck).Include(t => t.Driver).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.Status == status);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.StartedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Ok(new { total, page, pageSize, items });
    }
}
