using FleetHr.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Infrastructure;

public static class DbSeeder
{
    public static readonly Guid CompanyAlphaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid CompanyBetaId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid CompanyGammaId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private static readonly string[] FirstNames =
    [
        "Rafiqul", "Sajjad", "Mizanur", "Kamal", "Jamal", "Rashidul", "Delwar", "Faruk", "Habib", "Iqbal", "Jashim",
    ];

    private static readonly string[] LastNames =
    [
        "Islam", "Hossain", "Rahman", "Ahmed", "Mia", "Sarkar", "Sheikh", "Chowdhury", "Molla", "Bhuiyan",
    ];

    public static async Task SeedAsync(FleetHrDbContext db, IConfiguration configuration)
    {
        var demoPassword = configuration["Seed:DemoPassword"] ?? "ChangeMe123!";
        var passwordHash = PasswordHasher.Hash(demoPassword);
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(6));

        var existingCompanyCodes = await db.ClientCompanies
            .IgnoreQueryFilters()
            .Select(c => c.Code)
            .ToHashSetAsync();

        var companies = new[]
        {
            new ClientCompany { Id = CompanyAlphaId, Name = "Acme Client Alpha Ltd.", Code = "ALPHA" },
            new ClientCompany { Id = CompanyBetaId, Name = "Acme Client Beta Ltd.", Code = "BETA" },
            new ClientCompany { Id = CompanyGammaId, Name = "Acme Client Gamma Ltd.", Code = "GAMMA" },
        };

        foreach (var company in companies)
        {
            if (!existingCompanyCodes.Contains(company.Code))
            {
                await db.ClientCompanies.AddAsync(company);
            }
        }

        await db.SaveChangesAsync();

        var driverAlpha1UserId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");
        var existingEmails = await db.Users.IgnoreQueryFilters().Select(u => u.Email).ToHashSetAsync();
        var seedUsers = new[]
        {
            new User { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001"), ClientCompanyId = CompanyAlphaId, Email = "fleet.alpha@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.FleetManager, FullName = "Tariq Hasan" },
            new User { Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002"), ClientCompanyId = CompanyAlphaId, Email = "hr.alpha@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.HrOfficer, FullName = "Nusrat Jahan" },
            new User { Id = driverAlpha1UserId, ClientCompanyId = CompanyAlphaId, Email = "driver1.alpha@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.Driver, FullName = "Rafiqul Islam" },
            new User { Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001"), ClientCompanyId = CompanyBetaId, Email = "fleet.beta@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.FleetManager, FullName = "Kamrul Islam" },
            new User { Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002"), ClientCompanyId = CompanyBetaId, Email = "hr.beta@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.HrOfficer, FullName = "Farhana Akter" },
            new User { Id = Guid.Parse("cccccccc-0000-0000-0000-000000000001"), ClientCompanyId = CompanyGammaId, Email = "fleet.gamma@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.FleetManager, FullName = "Mahbub Alam" },
            new User { Id = Guid.Parse("cccccccc-0000-0000-0000-000000000002"), ClientCompanyId = CompanyGammaId, Email = "hr.gamma@acmelogistics.local", PasswordHash = passwordHash, Role = UserRoles.HrOfficer, FullName = "Sharmin Sultana" },
        };

        foreach (var user in seedUsers)
        {
            if (!existingEmails.Contains(user.Email))
            {
                await db.Users.AddAsync(user);
            }
        }

        await SeedFleetAsync(db, today, driverAlpha1UserId);
        await SeedHrLettersAsync(db);
        await db.SaveChangesAsync();
    }

    private static async Task SeedFleetAsync(FleetHrDbContext db, DateOnly today, Guid driverAlpha1UserId)
    {
        var existingRegs = await db.Trucks.IgnoreQueryFilters().Select(t => t.RegistrationNumber).ToHashSetAsync();
        var truckSpecs = new List<(Guid Id, Guid CompanyId, string Reg, int RegOffsetDays, int InsOffsetDays)>
        {
            (Guid.Parse("44444444-0000-0000-0000-000000000001"), CompanyAlphaId, "DHAKA-METRO-TA-11-1001", 90, 60),
            (Guid.Parse("44444444-0000-0000-0000-000000000002"), CompanyAlphaId, "DHAKA-METRO-TA-11-1002", 30, -2),
            (Guid.Parse("44444444-0000-0000-0000-000000000003"), CompanyBetaId, "DHAKA-METRO-TA-22-2001", 45, 45),
        };

        var companyTruckTargets = new (Guid CompanyId, int Prefix, int StartNum, int Count)[]
        {
            (CompanyAlphaId, 11, 1003, 28), // total 30 for Alpha
            (CompanyBetaId, 22, 2002, 24),  // total 25 for Beta
            (CompanyGammaId, 33, 3001, 25), // total 25 for Gamma (80 total)
        };

        foreach (var (companyId, prefix, startNum, count) in companyTruckTargets)
        {
            for (var i = 0; i < count; i++)
            {
                var reg = $"DHAKA-METRO-TA-{prefix}-{startNum + i}";
                var regOffset = (i % 12 == 0) ? -3 : (i % 7 == 0 ? 4 : 30 + (i * 7));
                var insOffset = (i % 15 == 0) ? -1 : (i % 9 == 0 ? 0 : 25 + (i * 5));
                truckSpecs.Add((Guid.NewGuid(), companyId, reg, regOffset, insOffset));
            }
        }

        foreach (var (id, companyId, reg, regOffset, insOffset) in truckSpecs)
        {
            if (!existingRegs.Contains(reg))
            {
                await db.Trucks.AddAsync(new Truck
                {
                    Id = id,
                    ClientCompanyId = companyId,
                    RegistrationNumber = reg,
                    RegistrationExpiryDate = today.AddDays(regOffset),
                    InsuranceExpiryDate = today.AddDays(insOffset),
                });
            }
        }

        var existingLicences = await db.Drivers.IgnoreQueryFilters().Select(d => d.LicenceNumber).ToHashSetAsync();
        var driverSpecs = new List<(Guid Id, Guid CompanyId, Guid? UserId, string Name, string Email, string Lang, string Licence, int LicOffsetDays)>
        {
            (Guid.Parse("55555555-0000-0000-0000-000000000001"), CompanyAlphaId, driverAlpha1UserId, "Rafiqul Islam", "driver1.alpha@acmelogistics.local", "bn", "DL-BD-10001", 5),
            (Guid.Parse("55555555-0000-0000-0000-000000000002"), CompanyAlphaId, null, "Sajjad Hossain", "driver2.alpha@acmelogistics.local", "en", "DL-BD-10002", -1),
            (Guid.Parse("55555555-0000-0000-0000-000000000003"), CompanyBetaId, null, "Mizanur Rahman", "driver1.beta@acmelogistics.local", "bn", "DL-BD-20001", 60),
        };

        var companyDriverTargets = new (Guid CompanyId, string Code, int StartNum, int Count)[]
        {
            (CompanyAlphaId, "alpha", 10003, 38), // total 40 for Alpha
            (CompanyBetaId, "beta", 20002, 34),   // total 35 for Beta
            (CompanyGammaId, "gamma", 30001, 35), // total 35 for Gamma (110 total)
        };

        var globalIdx = 3;
        foreach (var (companyId, code, startNum, count) in companyDriverTargets)
        {
            for (var i = 0; i < count; i++)
            {
                var num = startNum + i;
                var first = FirstNames[globalIdx % FirstNames.Length];
                var last = LastNames[(globalIdx / FirstNames.Length) % LastNames.Length];
                var lang = globalIdx % 2 == 0 ? "en" : "bn";
                var licOffset = (globalIdx % 14 == 0) ? -2 : (globalIdx % 8 == 0 ? 3 : 20 + (globalIdx % 90));
                driverSpecs.Add((
                    Guid.NewGuid(),
                    companyId,
                    null,
                    $"{first} {last} {num}",
                    $"driver{num}.{code}@acmelogistics.local",
                    lang,
                    $"DL-BD-{num}",
                    licOffset));
                globalIdx++;
            }
        }

        foreach (var (id, companyId, userId, name, email, lang, licence, licOffset) in driverSpecs)
        {
            if (!existingLicences.Contains(licence))
            {
                await db.Drivers.AddAsync(new Driver
                {
                    Id = id,
                    ClientCompanyId = companyId,
                    UserId = userId,
                    FullName = name,
                    Email = email,
                    PreferredLanguage = lang,
                    LicenceNumber = licence,
                    LicenceExpiryDate = today.AddDays(licOffset),
                });
            }
        }

        await db.SaveChangesAsync();

        if (!await db.Assignments.IgnoreQueryFilters().AnyAsync())
        {
            var truck1Id = Guid.Parse("44444444-0000-0000-0000-000000000001");
            var driver1Id = Guid.Parse("55555555-0000-0000-0000-000000000001");
            var assignment1 = new Assignment
            {
                Id = Guid.Parse("66666666-0000-0000-0000-000000000001"),
                ClientCompanyId = CompanyAlphaId,
                TruckId = truck1Id,
                DriverId = driver1Id,
                IsActive = true,
            };
            await db.Assignments.AddAsync(assignment1);

            var validBetaTruck = await db.Trucks.IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.ClientCompanyId == CompanyBetaId && t.RegistrationExpiryDate >= today && t.InsuranceExpiryDate >= today);
            var validBetaDriver = await db.Drivers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.ClientCompanyId == CompanyBetaId && d.LicenceExpiryDate >= today);
            if (validBetaTruck is not null && validBetaDriver is not null)
            {
                await db.Assignments.AddAsync(new Assignment
                {
                    Id = Guid.NewGuid(),
                    ClientCompanyId = CompanyBetaId,
                    TruckId = validBetaTruck.Id,
                    DriverId = validBetaDriver.Id,
                    IsActive = true,
                });
            }

            var validGammaTruck = await db.Trucks.IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.ClientCompanyId == CompanyGammaId && t.RegistrationExpiryDate >= today && t.InsuranceExpiryDate >= today);
            var validGammaDriver = await db.Drivers.IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.ClientCompanyId == CompanyGammaId && d.LicenceExpiryDate >= today);
            if (validGammaTruck is not null && validGammaDriver is not null)
            {
                await db.Assignments.AddAsync(new Assignment
                {
                    Id = Guid.NewGuid(),
                    ClientCompanyId = CompanyGammaId,
                    TruckId = validGammaTruck.Id,
                    DriverId = validGammaDriver.Id,
                    IsActive = true,
                });
            }

            await db.Trips.AddAsync(new Trip
            {
                Id = Guid.NewGuid(),
                ClientCompanyId = CompanyAlphaId,
                AssignmentId = assignment1.Id,
                TruckId = truck1Id,
                DriverId = driver1Id,
                IdempotencyKey = "seed-trip-alpha-001",
                Status = TripStatuses.Completed,
                OriginDepot = "Acme Central Depot",
                Destination = "Chittagong Port",
                StartedAtUtc = DateTime.UtcNow.AddDays(-2),
                CompletedAtUtc = DateTime.UtcNow.AddDays(-2).AddHours(6),
                ResponseSnapshotJson = "{}",
            });
        }
    }

    private static async Task SeedHrLettersAsync(FleetHrDbContext db)
    {
        if (await db.LetterTemplates.IgnoreQueryFilters().AnyAsync())
        {
            return;
        }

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
    }
}
