using GLMS_CORE_APP.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS_CORE_APP.Shared.Data;

/// <summary>
/// The EF Core database context for the GLMS system.
/// Configures all entity mappings, relationships, indexes, and constraints
/// for MSSQL via the SQL Server provider.
/// </summary>
public class GlmsDbContext(DbContextOptions<GlmsDbContext> options) : DbContext(options)
{
    public DbSet<User>           Users           => Set<User>();
    public DbSet<Client>         Clients         => Set<Client>();
    public DbSet<Contract>       Contracts       => Set<Contract>();
    public DbSet<LegalAgreement> LegalAgreements => Set<LegalAgreement>();
    public DbSet<SLA>            SLAs            => Set<SLA>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    public DbSet<CurrencyRate>   CurrencyRates   => Set<CurrencyRate>();
    public DbSet<AuditLog>       AuditLogs       => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── User ──────────────────────────────────────────────────────────────
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserId);

            entity.Property(u => u.FullName)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(u => u.Email)
                  .IsRequired()
                  .HasMaxLength(320);

            entity.HasIndex(u => u.Email)
                  .IsUnique();

            entity.Property(u => u.PasswordHash)
                  .IsRequired();

            entity.Property(u => u.Role)
                  .HasConversion<string>()
                  .HasMaxLength(50);
        });

        // ── Client ────────────────────────────────────────────────────────────
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(c => c.ClientId);

            entity.Property(c => c.Name)
                  .IsRequired()
                  .HasMaxLength(300);

            entity.Property(c => c.ContactEmail)
                  .IsRequired()
                  .HasMaxLength(320);

            entity.HasIndex(c => c.ContactEmail)
                  .IsUnique();

            entity.Property(c => c.CountryCode)
                  .IsRequired()
                  .HasMaxLength(2);

            entity.Property(c => c.PreferredCurrency)
                  .IsRequired()
                  .HasMaxLength(3);

            entity.Property(c => c.PhoneNumber)
                  .HasMaxLength(30);

            entity.Property(c => c.Address)
                  .HasMaxLength(500);

            entity.HasMany(c => c.Contracts)
                  .WithOne(ct => ct.Client)
                  .HasForeignKey(ct => ct.ClientId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Contract ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(c => c.ContractId);

            entity.Property(c => c.Title)
                  .IsRequired()
                  .HasMaxLength(300);

            entity.Property(c => c.Description)
                  .HasMaxLength(2000);

            entity.Property(c => c.Status)
                  .HasConversion<string>()
                  .HasMaxLength(50);

            entity.Property(c => c.Value)
                  .HasColumnType("decimal(18,4)");

            entity.Property(c => c.BaseCurrency)
                  .IsRequired()
                  .HasMaxLength(3);

            entity.HasIndex(c => c.Status);
            entity.HasIndex(c => c.EndDate);

            entity.HasMany(c => c.LegalAgreements)
                  .WithOne(la => la.Contract)
                  .HasForeignKey(la => la.ContractId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(c => c.SLAs)
                  .WithOne(s => s.Contract)
                  .HasForeignKey(s => s.ContractId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(c => c.ServiceRequests)
                  .WithOne(sr => sr.Contract)
                  .HasForeignKey(sr => sr.ContractId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── LegalAgreement ────────────────────────────────────────────────────
        modelBuilder.Entity<LegalAgreement>(entity =>
        {
            entity.HasKey(la => la.AgreementId);

            entity.Property(la => la.Title)
                  .IsRequired()
                  .HasMaxLength(300);

            entity.Property(la => la.DocumentUrl)
                  .IsRequired()
                  .HasMaxLength(2048);

            entity.Property(la => la.Version)
                  .HasMaxLength(50);

            entity.Property(la => la.Status)
                  .HasConversion<string>()
                  .HasMaxLength(50);

            entity.Property(la => la.Notes)
                  .HasMaxLength(2000);

            entity.HasIndex(la => la.Status);
            entity.HasIndex(la => la.ExpiryDate);
        });

        // ── SLA ───────────────────────────────────────────────────────────────
        modelBuilder.Entity<SLA>(entity =>
        {
            entity.HasKey(s => s.SLAId);

            entity.Property(s => s.MetricName)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.Property(s => s.MetricDescription)
                  .HasMaxLength(1000);

            entity.Property(s => s.TargetValue)
                  .HasColumnType("decimal(18,4)");

            entity.Property(s => s.Unit)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(s => s.Status)
                  .HasConversion<string>()
                  .HasMaxLength(50);

            entity.Property(s => s.BreachNotes)
                  .HasMaxLength(2000);

            entity.HasIndex(s => s.Status);
            entity.HasIndex(s => s.ReviewDate);
        });

        // ── ServiceRequest ────────────────────────────────────────────────────
        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(sr => sr.RequestId);

            entity.Property(sr => sr.Title)
                  .IsRequired()
                  .HasMaxLength(300);

            entity.Property(sr => sr.Description)
                  .IsRequired()
                  .HasMaxLength(4000);

            entity.Property(sr => sr.Priority)
                  .IsRequired()
                  .HasMaxLength(20);

            entity.Property(sr => sr.Status)
                  .HasConversion<string>()
                  .HasMaxLength(50);

            entity.Property(sr => sr.RejectionReason)
                  .HasMaxLength(1000);

            entity.Property(sr => sr.Notes)
                  .HasMaxLength(2000);

            entity.HasIndex(sr => sr.Status);
            entity.HasIndex(sr => sr.RaisedAt);

            // FK: raised by user
            entity.HasOne(sr => sr.RaisedBy)
                  .WithMany(u => u.ServiceRequests)
                  .HasForeignKey(sr => sr.RaisedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);

            // FK: assigned to user — explicit WithMany() required (two FKs to same table)
            entity.HasOne(sr => sr.AssignedTo)
                  .WithMany()
                  .HasForeignKey(sr => sr.AssignedToUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── CurrencyRate ──────────────────────────────────────────────────────
        modelBuilder.Entity<CurrencyRate>(entity =>
        {
            entity.HasKey(cr => cr.RateId);

            entity.Property(cr => cr.FromCurrency)
                  .IsRequired()
                  .HasMaxLength(3);

            entity.Property(cr => cr.ToCurrency)
                  .IsRequired()
                  .HasMaxLength(3);

            entity.Property(cr => cr.Rate)
                  .HasColumnType("decimal(18,6)");

            entity.Property(cr => cr.Source)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(cr => cr.ErrorMessage)
                  .HasMaxLength(1000);

            // Composite index — fast lookup of latest rate for a given currency pair
            entity.HasIndex(cr => new { cr.FromCurrency, cr.ToCurrency, cr.FetchedAt });
        });

        // ── AuditLog ──────────────────────────────────────────────────────────
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(al => al.LogId);

            entity.Property(al => al.EntityName)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(al => al.Action)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(al => al.SystemActor)
                  .HasMaxLength(100);

            entity.Property(al => al.Notes)
                  .HasMaxLength(2000);

            entity.Property(al => al.IpAddress)
                  .HasMaxLength(45);

            // No FK to User — audit logs must survive user deactivation
            entity.HasIndex(al => al.EntityName);
            entity.HasIndex(al => al.EntityId);
            entity.HasIndex(al => al.Timestamp);
        });
    }
}
