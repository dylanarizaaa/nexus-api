using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Academics;
using Nexus.Infrastructure.Persistence.Seed;

namespace Nexus.Infrastructure.Persistence.Configurations;

internal sealed class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> builder)
    {
        builder.ToTable("Professors");

        builder.HasKey(p => p.Id).HasName("PK_Professors");
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.FirstName).HasMaxLength(Professor.NameMaxLength).IsRequired();
        builder.Property(p => p.LastName).HasMaxLength(Professor.NameMaxLength).IsRequired();
        builder.Ignore(p => p.FullName);

        builder.HasData(CatalogSeed.Professors);
    }
}