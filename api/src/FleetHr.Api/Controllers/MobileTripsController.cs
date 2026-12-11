using System.Text.Json;
using FleetHr.Api.Domain;
using FleetHr.Api.Infrastructure;
using FleetHr.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Controllers;

public sealed record StartMobileTripRequest(string Destination, string? OriginDepot = null);

public sealed record MobileTripResponse(
    Guid TripId,
    Guid AssignmentId,
    Guid TruckId,
    string TruckRegistration,
    string Status,
    string OriginDepot,
    string Destination,
    DateTime StartedAtUtc,
    DateTime? CompletedAtUtc);

[ApiController]
[Route("api/v1/mobile")]
[Authorize(Roles = UserRoles.Driver)]
public sealed class MobileTripsController : ControllerBase
{
    private readonly FleetHrDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ComplianceService _complianceService;

    public MobileTripsController(FleetHrDbContext db, ITenantContext tenantContext, ComplianceService complianceService)
    {
        _db = db;
        _tenantContext = tenantContext;
        _complianceService = complianceService;
    }

    [HttpGet("assignment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActiveAssignment(CancellationToken cancellationToken)
    {
        var driver = await ResolveCurrentDriverAsync(cancellationToken);
        if (driver is null)
        {
            return NotFound(new ApiErrorResponse("DRIVER_NOT_FOUND", "No driver profile is linked to your account.", [], HttpContext.TraceIdentifier));
        }

        var assignment = await _db.Assignments
            .AsNoTracking()
            .Include(a => a.Truck)
            .Where(a => a.DriverId == driver.Id && a.IsActive)
            .OrderByDescending(a => a.AssignedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (assignment?.Truck is null)
        {
            return NotFound(new ApiErrorResponse("NO_ACTIVE_ASSIGNMENT", "You do not have an active truck assignment right now.", [], HttpContext.TraceIdentifier));
        }

        var issues = _complianceService.EvaluateCompliance(driver, assignment.Truck);
        return Ok(new
        {
            assignmentId = assignment.Id,
            driverName = driver.FullName,
            preferredLanguage = driver.PreferredLanguage,
            truckId = assignment.Truck.Id,
            truckRegistration = assignment.Truck.RegistrationNumber,
            canStartTrip = issues.Count == 0,
            complianceIssues = issues,
        });
    }

    [HttpPost("trips")]
    [ProducesResponseType(typeof(MobileTripResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartTrip(
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromBody] StartMobileTripRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return BadRequest(new ApiErrorResponse(
                "MISSING_IDEMPOTENCY_KEY",
                "Idempotency-Key header is required so retries do not create duplicate trips.",
                [new ApiErrorDetail("Idempotency-Key", "Header is required.")],
                HttpContext.TraceIdentifier));
        }

        if (string.IsNullOrWhiteSpace(request.Destination))
        {
            return UnprocessableEntity(new ApiErrorResponse(
                "VALIDATION_ERROR",
                "Destination is required to start a trip.",
                [new ApiErrorDetail("destination", "Destination is required.")],
                HttpContext.TraceIdentifier));
        }

        var driver = await ResolveCurrentDriverAsync(cancellationToken);
        if (driver is null)
        {
            return NotFound(new ApiErrorResponse("DRIVER_NOT_FOUND", "No driver profile is linked to your account.", [], HttpContext.TraceIdentifier));
        }

        var normalizedKey = idempotencyKey.Trim();
        var existingTrip = await _db.Trips
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.DriverId == driver.Id && t.IdempotencyKey == normalizedKey, cancellationToken);

        if (existingTrip is not null)
        {
            var cached = JsonSerializer.Deserialize<MobileTripResponse>(existingTrip.ResponseSnapshotJson);
            return Ok(cached);
        }

        var assignment = await _db.Assignments
            .Include(a => a.Truck)
            .Where(a => a.DriverId == driver.Id && a.IsActive)
            .OrderByDescending(a => a.AssignedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (assignment?.Truck is null)
        {
            return UnprocessableEntity(new ApiErrorResponse("NO_ACTIVE_ASSIGNMENT", "No active truck assignment found.", [], HttpContext.TraceIdentifier));
        }

        var issues = _complianceService.EvaluateCompliance(driver, assignment.Truck);
        if (issues.Count > 0)
        {
            return UnprocessableEntity(new ApiErrorResponse(
                "COMPLIANCE_EXPIRED",
                "Trip cannot start because one or more documents have expired in Dhaka time.",
                issues.Select(i => new ApiErrorDetail(i.FieldName, i.Message)).ToList(),
                HttpContext.TraceIdentifier));
        }

        var companyId = _tenantContext.ClientCompanyId ?? throw new UnauthorizedAccessException();
        var trip = new Trip
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = companyId,
            AssignmentId = assignment.Id,
            TruckId = assignment.Truck.Id,
            DriverId = driver.Id,
            IdempotencyKey = normalizedKey,
            Status = TripStatuses.InProgress,
            OriginDepot = string.IsNullOrWhiteSpace(request.OriginDepot) ? "Acme Central Depot" : request.OriginDepot.Trim(),
            Destination = request.Destination.Trim(),
            StartedAtUtc = DateTime.UtcNow,
        };

        var payload = new MobileTripResponse(
            trip.Id,
            trip.AssignmentId,
            trip.TruckId,
            assignment.Truck.RegistrationNumber,
            trip.Status,
            trip.OriginDepot,
            trip.Destination,
            trip.StartedAtUtc,
            trip.CompletedAtUtc);

        trip.ResponseSnapshotJson = JsonSerializer.Serialize(payload);
        await _db.Trips.AddAsync(trip, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return Created($"/api/v1/mobile/trips/{trip.Id}", payload);
    }

    [HttpPost("trips/{id:guid}/complete")]
    public async Task<IActionResult> CompleteTrip(Guid id, CancellationToken cancellationToken)
    {
        var driver = await ResolveCurrentDriverAsync(cancellationToken);
        if (driver is null)
        {
            return NotFound(new ApiErrorResponse("DRIVER_NOT_FOUND", "No driver profile is linked to your account.", [], HttpContext.TraceIdentifier));
        }

        var trip = await _db.Trips.Include(t => t.Truck).FirstOrDefaultAsync(t => t.Id == id && t.DriverId == driver.Id, cancellationToken);
        if (trip is null)
        {
            return NotFound(new ApiErrorResponse("TRIP_NOT_FOUND", "Trip not found.", [], HttpContext.TraceIdentifier));
        }

        if (trip.Status != TripStatuses.Completed)
        {
            trip.Status = TripStatuses.Completed;
            trip.CompletedAtUtc = DateTime.UtcNow;
            var payload = new MobileTripResponse(
                trip.Id,
                trip.AssignmentId,
                trip.TruckId,
                trip.Truck?.RegistrationNumber ?? string.Empty,
                trip.Status,
                trip.OriginDepot,
                trip.Destination,
                trip.StartedAtUtc,
                trip.CompletedAtUtc);
            trip.ResponseSnapshotJson = JsonSerializer.Serialize(payload);
            await _db.SaveChangesAsync(cancellationToken);
            return Ok(payload);
        }

        return Ok(JsonSerializer.Deserialize<MobileTripResponse>(trip.ResponseSnapshotJson));
    }

    private async Task<Driver?> ResolveCurrentDriverAsync(CancellationToken cancellationToken)
    {
        var userId = _tenantContext.UserId;
        if (userId is null)
        {
            return null;
        }

        return await _db.Drivers.FirstOrDefaultAsync(d => d.UserId == userId.Value, cancellationToken);
    }
}
