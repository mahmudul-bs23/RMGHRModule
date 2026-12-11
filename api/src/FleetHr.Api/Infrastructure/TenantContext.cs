using System.Security.Claims;

namespace FleetHr.Api.Infrastructure;

public interface ITenantContext
{
    Guid? ClientCompanyId { get; }
    Guid? UserId { get; }
    string? Role { get; }
}

public sealed class HttpTenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpTenantContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? ClientCompanyId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.User.FindFirstValue("client_company_id");
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public Guid? UserId
    {
        get
        {
            var raw = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _httpContextAccessor.HttpContext?.User.FindFirstValue("sub");
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public string? Role => _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
}
