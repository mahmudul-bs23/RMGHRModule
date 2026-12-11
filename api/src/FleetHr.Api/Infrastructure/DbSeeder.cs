using FleetHr.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Infrastructure;

public static class DbSeeder
{
    public static readonly Guid CompanyAlphaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid CompanyBetaId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid CompanyGammaId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static async Task SeedAsync(FleetHrDbContext db, IConfiguration configuration)
    {
        if (await db.ClientCompanies.IgnoreQueryFilters().AnyAsync())
        {
            return;
        }

        var demoPassword = configuration["Seed:DemoPassword"] ?? "ChangeMe123!";
        var passwordHash = PasswordHasher.Hash(demoPassword);
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(6));

        var companies = new[]
        {
            new ClientCompany { Id = CompanyAlphaId, Name = "Acme Client Alpha Ltd.", Code = "ALPHA" },
            new ClientCompany { Id = CompanyBetaId, Name = "Acme Client Beta Ltd.", Code = "BETA" },
            new ClientCompany { Id = CompanyGammaId, Name = "Acme Client Gamma Ltd.", Code = "GAMMA" },
        };
        await db.ClientCompanies.AddRangeAsync(companies);

        var driverAlpha1UserId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");
        var users = new[]
        {
            new User { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001"), ClientCompanyId = CompanyAlphaId, Email = "fleet.alpha@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.FleetManager, FullName = "Tariq Hasan" },
            new User { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002"), ClientCompanyId = CompanyAlphaId, Email = "hr.alpha@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.HrOfficer, FullName = "Nusrat Jahan" },
            new User { Id = driverAlpha1UserId, ClientCompanyId = CompanyAlphaId, Email = "driver1.alpha@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.Driver, FullName = "Rafiqul Islam" },
            new User { Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001"), ClientCompanyId = CompanyBetaId, Email = "fleet.beta@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.FleetManager, FullName = "Kamrul Islam" },
            new User { Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002"), ClientCompanyId = CompanyBetaId, Email = "hr.beta@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.HrOfficer, FullName = "Farhana Akter" },
        };
        await db.Users.AddRangeAsync(users);

        var truck1 = new Truck { Id = Guid.Parse("44444444-0000-0000-0000-000000000001"), ClientCompanyId = CompanyAlphaId, RegistrationNumber = "DHAKA-METRO-TA-11-1001", RegistrationExpiryDate = today.AddDays(90), InsuranceExpiryDate = today.AddDays(60) };
        var truck2Expired = new Truck { Id = Guid.Parse("44444444-0000-0000-0000-000000000002"), ClientCompanyId = CompanyAlphaId, RegistrationNumber = "DHAKA-METRO-TA-11-1002", RegistrationExpiryDate = today.AddDays(30), InsuranceExpiryDate = today.AddDays(-2) };
        var truckBeta = new Truck { Id = Guid.Parse("44444444-0000-0000-0000-000000000003"), ClientCompanyId = CompanyBetaId, RegistrationNumber = "DHAKA-METRO-TA-22-2001", RegistrationExpiryDate = today.AddDays(45), InsuranceExpiryDate = today.AddDays(45) };
        await db.Trucks.AddRangeAsync(truck1, truck2Expired, truckBeta);

        var driver1 = new Driver { Id = Guid.Parse("55555555-0000-0000-0000-000000000001"), ClientCompanyId = CompanyAlphaId, UserId = driverAlpha1UserId, FullName = "Rafiqul Islam", Email = "driver1.alpha@acmelogistics.local", PreferredLanguage = "bn", LicenceNumber = "DL-BD-10001", LicenceExpiryDate = today.AddDays(5) };
        var driver2 = new Driver { Id = Guid.Parse("55555555-0000-0000-0000-000000000002"), ClientCompanyId = CompanyAlphaId, FullName = "Sajjad Hossain", Email = "driver2.alpha@acmelogistics.local", PreferredLanguage = "en", LicenceNumber = "DL-BD-10002", LicenceExpiryDate = today.AddDays(-1) };
        var driverBeta = new Driver { Id = Guid.Parse("55555555-0000-0000-0000-000000000003"), ClientCompanyId = CompanyBetaId, FullName = "Mizanur Rahman", Email = "driver1.beta@acmelogistics.local", PreferredLanguage = "bn", LicenceNumber = "DL-BD-20001", LicenceExpiryDate = today.AddDays(60) };
        await db.Drivers.AddRangeAsync(driver1, driver2, driverBeta);

        var assignment1 = new Assignment { Id = Guid.Parse("66666666-0000-0000-0000-000000000001"), ClientCompanyId = CompanyAlphaId, TruckId = truck1.Id, DriverId = driver1.Id, IsActive = true };
        await db.Assignments.AddAsync(assignment1);

        var template = new LetterTemplate
        {
            Id = Guid.Parse("77777777-0000-0000-0000-000000000001"),
            ClientCompanyId = CompanyAlphaId,
            Name = "Document Expiry Warning",
            SubjectEn = "Action Required: {{DocumentType}} Expiring on {{ExpiryDate}}",
            BodyEn = "Dear {{DriverName}}, your {{DocumentType}} ({{LicenceNumber}}) for {{ClientCompanyName}} expires on {{ExpiryDate}}. Please renew immediately.",
            SubjectBn = "জরুরি বিজ্ঞপ্তি: {{DocumentType}} মেয়াদ শেষ হবে {{ExpiryDate}}",
            BodyBn = "প্রিয় {{DriverName}}, {{ClientCompanyName}}-এর জন্য আপনার {{DocumentType}} ({{LicenceNumber}}) এর মেয়াদ {{ExpiryDate}} তারিখে শেষ হবে। অনুগ্রহ করে দ্রুত নবায়ন করুন।",
        };
        await db.LetterTemplates.AddAsync(template);

        var ruleExpiring = new LetterRule
        {
            Id = Guid.Parse("88888888-0000-0000-0000-000000000001"),
            ClientCompanyId = CompanyAlphaId,
            TemplateId = template.Id,
            Name = "7-Day Licence Expiry Warning",
            TriggerType = RuleTriggerTypes.ExpiringSoon,
            DocumentType = DocumentTypes.DriverLicence,
            DaysThreshold = 7,
            Priority = 50,
            CooldownDays = 7,
            IsActive = true,
        };
        await db.LetterRules.AddAsync(ruleExpiring);

        await db.SaveChangesAsync();
    }
}
