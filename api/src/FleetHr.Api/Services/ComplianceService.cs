using FleetHr.Api.Domain;

namespace FleetHr.Api.Services;

public sealed record ExpiredDocumentIssue(string DocumentType, string FieldName, DateOnly ExpiryDate, string Message);

public sealed class ComplianceService
{
    private readonly IDhakaClock _clock;

    public ComplianceService(IDhakaClock clock)
    {
        _clock = clock;
    }

    public IReadOnlyList<ExpiredDocumentIssue> EvaluateCompliance(Driver driver, Truck truck)
    {
        var todayDhaka = _clock.TodayDhaka;
        var issues = new List<ExpiredDocumentIssue>();

        // Valid through 23:59:59 Asia/Dhaka on ExpiryDate; expired only when ExpiryDate < todayDhaka.
        if (driver.LicenceExpiryDate < todayDhaka)
        {
            issues.Add(new ExpiredDocumentIssue(
                DocumentTypes.DriverLicence,
                nameof(Driver.LicenceExpiryDate),
                driver.LicenceExpiryDate,
                $"Driver licence expired on {driver.LicenceExpiryDate:yyyy-MM-dd} (Dhaka time)."));
        }

        if (truck.RegistrationExpiryDate < todayDhaka)
        {
            issues.Add(new ExpiredDocumentIssue(
                DocumentTypes.TruckRegistration,
                nameof(Truck.RegistrationExpiryDate),
                truck.RegistrationExpiryDate,
                $"Truck registration expired on {truck.RegistrationExpiryDate:yyyy-MM-dd} (Dhaka time)."));
        }

        if (truck.InsuranceExpiryDate < todayDhaka)
        {
            issues.Add(new ExpiredDocumentIssue(
                DocumentTypes.TruckInsurance,
                nameof(Truck.InsuranceExpiryDate),
                truck.InsuranceExpiryDate,
                $"Truck insurance expired on {truck.InsuranceExpiryDate:yyyy-MM-dd} (Dhaka time)."));
        }

        return issues;
    }
}
