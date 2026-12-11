using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FleetHr.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FleetHr.Api.Controllers;

public sealed record LoginRequest(string Email, string Password);
public sealed record LoginResponse(string AccessToken, string Role, Guid ClientCompanyId, string FullName);

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly FleetHrDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _env;

    public AuthController(FleetHrDbContext db, IConfiguration configuration, IHostEnvironment env)
    {
        _db = db;
        _configuration = configuration;
        _env = env;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Unauthorized(new ApiErrorResponse("INVALID_CREDENTIALS", "Email and password are required.", [], HttpContext.TraceIdentifier));
        }

        var user = await _db.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == request.Email.Trim() && u.IsActive, cancellationToken);

        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized(new ApiErrorResponse("INVALID_CREDENTIALS", "Invalid email or password.", [], HttpContext.TraceIdentifier));
        }

        var signingKey = _configuration["Jwt:SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKey))
        {
            signingKey = _env.IsDevelopment()
                ? "DevOnlyFallbackKey_MustBe32CharsMinimum_123456"
                : throw new InvalidOperationException("Jwt:SigningKey is missing.");
        }
        var issuer = _configuration["Jwt:Issuer"] ?? "AcmeLogistics.FleetHr";
        var audience = _configuration["Jwt:Audience"] ?? "AcmeLogistics.Clients";
        var expMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out var mins) ? mins : 480;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("client_company_id", user.ClientCompanyId.ToString()),
            new Claim("full_name", user.FullName),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expMinutes),
            signingCredentials: creds);

        var encoded = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new LoginResponse(encoded, user.Role, user.ClientCompanyId, user.FullName));
    }
}
