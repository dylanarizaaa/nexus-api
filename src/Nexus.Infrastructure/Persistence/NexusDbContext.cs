using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Nexus.Domain.Academics;
using Nexus.Domain.Students;
using Nexus.Infrastructure.Persistence.Configurations;

namespace Nexus.Infrastructure.Persistence;

public sealed class NexusDbContext(DbContextOptions<NexusDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<Professor> Professors => Set<Professor>();

    public DbSet<CreditProgram> CreditPrograms => Set<CreditProgram>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        BumpStudentVersions();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        BumpStudentVersions();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NexusDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Todas las fechas se guardan en UTC; al leerlas se marcan como UTC para serializarlas con "Z".
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    private void BumpStudentVersions()
    {
        foreach (var entry in ChangeTracker.Entries<Student>().Where(e => e.State == EntityState.Modified))
        {
            var version = entry.Property<int>(StudentConfiguration.VersionProperty);
            version.CurrentValue = version.OriginalValue + 1;
        }
    }

    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime(),
        value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}