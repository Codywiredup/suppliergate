using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SupplierGate.Api.Models;

namespace SupplierGate.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Assessment> Assessments => Set<Assessment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<AssessmentStatus>().HaveConversion<string>();
        configurationBuilder.Properties<RiskLevel>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>(supplier =>
        {
            supplier.Property(s => s.Name).HasMaxLength(Supplier.NameMaxLength);
            supplier.Property(s => s.ContactEmail).HasMaxLength(Supplier.ContactEmailMaxLength);
            // Assessments are kept for audit, so a supplier that has any cannot be deleted.
            supplier.HasMany(s => s.Assessments)
                .WithOne()
                .HasForeignKey(a => a.SupplierId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // SQLite does not store DateTime.Kind, so mark values as UTC when reading them back.
    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value,
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
