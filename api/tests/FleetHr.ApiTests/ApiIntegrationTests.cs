using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FleetHr.Api.Controllers;
using FleetHr.Api.Domain;
using FleetHr.Api.Infrastructure;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FleetHr.ApiTests;

public sealed class FleetHrApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _dbName = $"FleetHrApiTestDb_{Guid.NewGuid():N}";

    public string ConnectionString =>
        $@"Server=localhost\SQLEXPRESS;Database={_dbName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = ConnectionString,
                ["Jwt:SigningKey"] = "ApiTestsSigningKey_MustBe32CharsMinimum_999",
                ["Seed:DemoPassword"] = "TestPass123!",
                ["Smtp:Host"] = "",
            });
        });
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public new async Task DisposeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FleetHrDbContext>();
        await db.Database.EnsureDeletedAsync();
        await base.DisposeAsync();
    }
}

public sealed class ApiIntegrationTests : IClassFixture<FleetHrApiFactory>
{
    private readonly FleetHrApiFactory _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(FleetHrApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> LoginAsAsync(string email)
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "TestPass123!"));
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.AccessToken;
    }

    [Fact(DisplayName = "Auth_Login_Valid_Returns_200_And_Invalid_Returns_401")]
    public async Task AuthLoginValidReturns200AndInvalidReturns401()
    {
        var bad = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("fleet.alpha@acmelogistics.local", "WrongPass!"));
        bad.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var token = await LoginAsAsync("fleet.alpha@acmelogistics.local");
        token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact(DisplayName = "RoleAuthorization_Driver_Calling_FleetManager_Endpoint_Returns_403")]
    public async Task RoleAuthorizationDriverCallingFleetManagerEndpointReturns403()
    {
        var token = await LoginAsAsync("driver1.alpha@acmelogistics.local");
        using var req = new HttpRequestMessage(HttpMethod.Get, "/api/fleet/trucks");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.SendAsync(req);

        resp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact(DisplayName = "MobileTrip_Missing_IdempotencyKey_Returns_400_PhoneFriendlyError")]
    public async Task MobileTripMissingIdempotencyKeyReturns400PhoneFriendlyError()
    {
        var token = await LoginAsAsync("driver1.alpha@acmelogistics.local");
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/mobile/trips");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Content = JsonContent.Create(new StartMobileTripRequest("Chittagong Port"));

        var resp = await _client.SendAsync(req);

        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var json = await resp.Content.ReadAsStringAsync();
        json.Should().Contain("MISSING_IDEMPOTENCY_KEY");
        json.Should().Contain("Idempotency-Key");
    }

    [Fact(DisplayName = "MobileTrip_Retry_With_Same_IdempotencyKey_Does_Not_Create_Second_Trip")]
    public async Task MobileTripRetryWithSameIdempotencyKeyDoesNotCreateSecondTrip()
    {
        var token = await LoginAsAsync("driver1.alpha@acmelogistics.local");
        var key = $"trip-key-{Guid.NewGuid():N}";

        using var req1 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/mobile/trips");
        req1.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req1.Headers.Add("Idempotency-Key", key);
        req1.Content = JsonContent.Create(new StartMobileTripRequest("Gazipur Hub"));

        var resp1 = await _client.SendAsync(req1);
        resp1.StatusCode.Should().Be(HttpStatusCode.Created);
        var trip1 = await resp1.Content.ReadFromJsonAsync<MobileTripResponse>();

        using var req2 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/mobile/trips");
        req2.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req2.Headers.Add("Idempotency-Key", key);
        req2.Content = JsonContent.Create(new StartMobileTripRequest("Gazipur Hub"));

        var resp2 = await _client.SendAsync(req2);
        resp2.StatusCode.Should().Be(HttpStatusCode.OK);
        var trip2 = await resp2.Content.ReadFromJsonAsync<MobileTripResponse>();

        trip2!.TripId.Should().Be(trip1!.TripId);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FleetHrDbContext>();
        var count = await db.Trips.IgnoreQueryFilters().CountAsync(t => t.IdempotencyKey == key);
        count.Should().Be(1);
    }

    [Fact(DisplayName = "TripStart_Blocked_When_Document_Expired_After_Assignment")]
    public async Task TripStartBlockedWhenDocumentExpiredAfterAssignment()
    {
        var fleetToken = await LoginAsAsync("fleet.alpha@acmelogistics.local");
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(6));

        // Create a valid truck & driver with linked user, assign them, then expire truck insurance.
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FleetHrDbContext>();
        var driverUser = new User
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = DbSeeder.CompanyAlphaId,
            Email = $"expdriver.{Guid.NewGuid():N}@acmelogistics.local",
            PasswordHash = PasswordHasher.Hash("TestPass123!"),
            Role = UserRoles.Driver,
            FullName = "Expired Trip Driver",
        };
        var driver = new Driver
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = DbSeeder.CompanyAlphaId,
            UserId = driverUser.Id,
            FullName = driverUser.FullName,
            Email = driverUser.Email,
            PreferredLanguage = "en",
            LicenceNumber = $"DL-{Guid.NewGuid():N}"[..16],
            LicenceExpiryDate = today.AddDays(30),
        };
        var truck = new Truck
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = DbSeeder.CompanyAlphaId,
            RegistrationNumber = $"TRK-{Guid.NewGuid():N}"[..16],
            RegistrationExpiryDate = today.AddDays(30),
            InsuranceExpiryDate = today.AddDays(30),
        };
        var assignment = new Assignment
        {
            Id = Guid.NewGuid(),
            ClientCompanyId = DbSeeder.CompanyAlphaId,
            TruckId = truck.Id,
            DriverId = driver.Id,
            IsActive = true,
        };
        await db.Users.AddAsync(driverUser);
        await db.Drivers.AddAsync(driver);
        await db.Trucks.AddAsync(truck);
        await db.Assignments.AddAsync(assignment);
        await db.SaveChangesAsync();

        // Now expire truck insurance after assignment was created.
        truck.InsuranceExpiryDate = today.AddDays(-1);
        await db.SaveChangesAsync();

        _ = fleetToken;
        var driverToken = await LoginAsAsync(driverUser.Email);
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/mobile/trips");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", driverToken);
        req.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
        req.Content = JsonContent.Create(new StartMobileTripRequest("Narayanganj"));

        var resp = await _client.SendAsync(req);

        resp.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        var body = await resp.Content.ReadAsStringAsync();
        body.Should().Contain("COMPLIANCE_EXPIRED");
    }

    [Fact(DisplayName = "TenantIsolation_CompanyA_Cannot_Access_CompanyB_Records")]
    public async Task TenantIsolationCompanyACannotAccessCompanyBRecords()
    {
        var tokenAlpha = await LoginAsAsync("fleet.alpha@acmelogistics.local");
        var betaTruckId = Guid.Parse("44444444-0000-0000-0000-000000000003");

        using var req = new HttpRequestMessage(HttpMethod.Get, $"/api/fleet/trucks/{betaTruckId}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenAlpha);

        var resp = await _client.SendAsync(req);

        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = "RuleDryRun_Returns_Preview_Without_Sending_Or_Persisting_Outbox")]
    public async Task RuleDryRunReturnsPreviewWithoutSendingOrPersistingOutbox()
    {
        var hrToken = await LoginAsAsync("hr.alpha@acmelogistics.local");
        var ruleId = Guid.Parse("88888888-0000-0000-0000-000000000001");

        using var req = new HttpRequestMessage(HttpMethod.Post, $"/api/hr/rules/{ruleId}/dry-run");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", hrToken);

        var resp = await _client.SendAsync(req);

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        doc.RootElement.GetProperty("dryRun").GetBoolean().Should().BeTrue();
        doc.RootElement.GetProperty("totalMatched").GetInt32().Should().BeGreaterThanOrEqualTo(1);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FleetHrDbContext>();
        var outboxCount = await db.LetterOutbox.IgnoreQueryFilters().CountAsync();
        outboxCount.Should().Be(0);
    }
}
