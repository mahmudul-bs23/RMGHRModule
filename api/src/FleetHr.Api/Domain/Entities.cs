namespace FleetHr.Api.Domain;

public static class UserRoles
{
    public const string FleetManager = "FleetManager";
    public const string HrOfficer = "HrOfficer";
    public const string Driver = "Driver";
}

public static class DocumentTypes
{
    public const string DriverLicence = "DriverLicence";
    public const string TruckRegistration = "TruckRegistration";
    public const string TruckInsurance = "TruckInsurance";
}

public static class RuleTriggerTypes
{
    public const string ExpiringSoon = "ExpiringSoon";
    public const string Expired = "Expired";
}

public static class OutboxStatuses
{
    public const string Pending = "Pending";
    public const string RetryScheduled = "RetryScheduled";
    public const string Sent = "Sent";
    public const string Failed = "Failed";
}

public static class TripStatuses
{
    public const string InProgress = "InProgress";
    public const string Completed = "Completed";
}

public interface ITenantScoped
{
    Guid ClientCompanyId { get; set; }
}

public sealed class ClientCompany
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class User : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = UserRoles.FleetManager;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class Truck : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public DateOnly RegistrationExpiryDate { get; set; }
    public DateOnly InsuranceExpiryDate { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class Driver : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public Guid? UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = "en";
    public string LicenceNumber { get; set; } = string.Empty;
    public DateOnly LicenceExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class Assignment : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public Guid TruckId { get; set; }
    public Guid DriverId { get; set; }
    public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public Truck? Truck { get; set; }
    public Driver? Driver { get; set; }
}

public sealed class Trip : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public Guid AssignmentId { get; set; }
    public Guid TruckId { get; set; }
    public Guid DriverId { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public string Status { get; set; } = TripStatuses.InProgress;
    public string OriginDepot { get; set; } = "Acme Central Depot";
    public string Destination { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
    public string ResponseSnapshotJson { get; set; } = string.Empty;

    public Truck? Truck { get; set; }
    public Driver? Driver { get; set; }
}

public sealed class LetterTemplate : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SubjectEn { get; set; } = string.Empty;
    public string BodyEn { get; set; } = string.Empty;
    public string SubjectBn { get; set; } = string.Empty;
    public string BodyBn { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class LetterRule : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public Guid TemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TriggerType { get; set; } = RuleTriggerTypes.ExpiringSoon;
    public string DocumentType { get; set; } = DocumentTypes.DriverLicence;
    public int DaysThreshold { get; set; } = 7;
    public int Priority { get; set; } = 10;
    public int CooldownDays { get; set; } = 7;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public LetterTemplate? Template { get; set; }
}

public sealed class LetterOutbox : ITenantScoped
{
    public Guid Id { get; set; }
    public Guid ClientCompanyId { get; set; }
    public Guid DriverId { get; set; }
    public Guid RuleId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string Language { get; set; } = "en";
    public string RecipientEmail { get; set; } = string.Empty;
    public string RenderedSubject { get; set; } = string.Empty;
    public string RenderedBody { get; set; } = string.Empty;
    public string Status { get; set; } = OutboxStatuses.Pending;
    public int AttemptCount { get; set; }
    public int MaxAttempts { get; set; } = 3;
    public DateTime? NextRetryAtUtc { get; set; }
    public string? LastError { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
