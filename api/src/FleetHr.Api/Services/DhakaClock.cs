namespace FleetHr.Api.Services;

public interface IDhakaClock
{
    DateTime UtcNow { get; }
    DateOnly TodayDhaka { get; }
    DateOnly ToDhakaDate(DateTime utcDateTime);
}

public sealed class DhakaClock : IDhakaClock
{
    private static readonly TimeZoneInfo DhakaZone = ResolveDhakaTimeZone();

    public DateTime UtcNow => DateTime.UtcNow;

    public DateOnly TodayDhaka => ToDhakaDate(UtcNow);

    public DateOnly ToDhakaDate(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        var dhakaTime = TimeZoneInfo.ConvertTimeFromUtc(utc, DhakaZone);
        return DateOnly.FromDateTime(dhakaTime);
    }

    private static TimeZoneInfo ResolveDhakaTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Dhaka");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Bangladesh Standard Time");
        }
    }
}
