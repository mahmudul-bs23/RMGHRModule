using FleetHr.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FleetHr.Api.Infrastructure;

public sealed class FleetHrDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;

    public FleetHrDbContext(DbContextOptions<FleetHrDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<ClientCompany> ClientCompanies => Set<ClientCompany>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Truck> Trucks => Set<Truck>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<LetterTemplate> LetterTemplates => Set<LetterTemplate>();
    public DbSet<LetterRule> LetterRules => Set<LetterRule>();
    public DbSet<LetterOutbox> LetterOutbox => Set<LetterOutbox>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ClientCompany>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Code).HasMaxLength(50).IsRequired();
            b.HasIndex(e => e.Code).IsUnique().HasDatabaseName("UQ_ClientCompanies_Code");
        });

        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Email).HasMaxLength(256).IsRequired();
            b.Property(e => e.PasswordHash).HasMaxLength(512).IsRequired();
            b.Property(e => e.Role).HasMaxLength(32).IsRequired();
            b.Property(e => e.FullName).HasMaxLength(150).IsRequired();
            b.HasIndex(e => new { e.ClientCompanyId, e.Email }).IsUnique().HasDatabaseName("UQ_Users_ClientCompany_Email");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<Truck>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.RegistrationNumber).HasMaxLength(64).IsRequired();
            b.Property(e => e.RegistrationExpiryDate).HasColumnType("date");
            b.Property(e => e.InsuranceExpiryDate).HasColumnType("date");
            b.Property(e => e.Status).HasMaxLength(32).IsRequired();
            b.HasIndex(e => new { e.ClientCompanyId, e.RegistrationNumber }).IsUnique().HasDatabaseName("UQ_Trucks_ClientCompany_Reg");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<Driver>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.FullName).HasMaxLength(150).IsRequired();
            b.Property(e => e.Email).HasMaxLength(256).IsRequired();
            b.Property(e => e.PreferredLanguage).HasMaxLength(8).IsRequired();
            b.Property(e => e.LicenceNumber).HasMaxLength(64).IsRequired();
            b.Property(e => e.LicenceExpiryDate).HasColumnType("date");
            b.HasIndex(e => new { e.ClientCompanyId, e.LicenceNumber }).IsUnique().HasDatabaseName("UQ_Drivers_ClientCompany_Licence");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<Assignment>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasOne(e => e.Truck).WithMany().HasForeignKey(e => e.TruckId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(e => e.Driver).WithMany().HasForeignKey(e => e.DriverId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(e => new { e.ClientCompanyId, e.DriverId, e.IsActive }).HasDatabaseName("IX_Assignments_Tenant_Active");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<Trip>(b =>
        {
            b.HasKey(e => e.Id);
            b.HasOne(e => e.Truck).WithMany().HasForeignKey(e => e.TruckId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne(e => e.Driver).WithMany().HasForeignKey(e => e.DriverId).OnDelete(DeleteBehavior.Restrict);
            b.Property(e => e.IdempotencyKey).HasMaxLength(128).IsRequired();
            b.Property(e => e.Status).HasMaxLength(32).IsRequired();
            b.Property(e => e.OriginDepot).HasMaxLength(150).IsRequired();
            b.Property(e => e.Destination).HasMaxLength(150).IsRequired();
            b.HasIndex(e => new { e.ClientCompanyId, e.DriverId, e.IdempotencyKey }).IsUnique().HasDatabaseName("UQ_Trips_Idempotency");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<LetterTemplate>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(120).IsRequired();
            b.Property(e => e.SubjectEn).HasMaxLength(300).IsRequired();
            b.Property(e => e.SubjectBn).HasMaxLength(300).IsRequired();
            b.HasIndex(e => new { e.ClientCompanyId, e.Name }).IsUnique().HasDatabaseName("UQ_LetterTemplates_ClientCompany_Name");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<LetterRule>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(120).IsRequired();
            b.Property(e => e.TriggerType).HasMaxLength(32).IsRequired();
            b.Property(e => e.DocumentType).HasMaxLength(32).IsRequired();
            b.HasOne(e => e.Template).WithMany().HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(e => new { e.ClientCompanyId, e.IsActive, e.Priority }).HasDatabaseName("IX_LetterRules_Tenant_Active_Priority");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });

        modelBuilder.Entity<LetterOutbox>(b =>
        {
            b.HasKey(e => e.Id);
            b.Property(e => e.DocumentType).HasMaxLength(32).IsRequired();
            b.Property(e => e.Language).HasMaxLength(8).IsRequired();
            b.Property(e => e.RecipientEmail).HasMaxLength(256).IsRequired();
            b.Property(e => e.RenderedSubject).HasMaxLength(300).IsRequired();
            b.Property(e => e.Status).HasMaxLength(32).IsRequired();
            b.HasIndex(e => new { e.ClientCompanyId, e.DriverId, e.RuleId, e.DocumentType, e.CreatedAtUtc })
                .HasDatabaseName("IX_LetterOutbox_Cooldown");
            b.HasIndex(e => new { e.Status, e.NextRetryAtUtc }).HasDatabaseName("IX_LetterOutbox_Worker");
            b.HasQueryFilter(e => _tenantContext.ClientCompanyId == null || e.ClientCompanyId == _tenantContext.ClientCompanyId);
        });
    }
}
