using System.Text.RegularExpressions;

namespace FleetHr.Api.Services;

public static partial class SafeTextTemplateRenderer
{
    public static readonly IReadOnlySet<string> AllowedPlaceholders = new HashSet<string>(StringComparer.Ordinal)
    {
        "DriverName",
        "LicenceNumber",
        "TruckRegistration",
        "DocumentType",
        "ExpiryDate",
        "ClientCompanyName",
    };

    [GeneratedRegex(@"\{\{([A-Za-z0-9_]+)\}\}", RegexOptions.CultureInvariant)]
    private static partial Regex PlaceholderRegex();

    public static IReadOnlyList<string> FindUnknownPlaceholders(string templateText)
    {
        if (string.IsNullOrEmpty(templateText))
        {
            return [];
        }

        var unknown = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match match in PlaceholderRegex().Matches(templateText))
        {
            var token = match.Groups[1].Value;
            if (!AllowedPlaceholders.Contains(token))
            {
                unknown.Add(token);
            }
        }

        return unknown.ToList();
    }

    public static string Render(string templateText, IReadOnlyDictionary<string, string> values)
    {
        if (string.IsNullOrEmpty(templateText))
        {
            return string.Empty;
        }

        return PlaceholderRegex().Replace(templateText, match =>
        {
            var key = match.Groups[1].Value;
            if (!AllowedPlaceholders.Contains(key))
            {
                return match.Value;
            }

            return values.TryGetValue(key, out var replacement) ? replacement : string.Empty;
        });
    }
}
