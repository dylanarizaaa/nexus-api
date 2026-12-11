using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Academics;
using Nexus.Infrastructure.Persistence.Seed;

namespace Nexus.Infrastructure.Persistence.Configurations;

internal sealed class CreditProgramConfiguration : IEntityTypeConfiguration<CreditProgram>
{
    public void Configure(EntityTypeBuilder<CreditProgram> builder)
    {
        builder.ToTable("CreditPrograms");

        builder.HasKey(p => p.Id).HasName("PK_CreditPrograms");
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Name).HasMaxLength(CreditProgram.NameMaxLength).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(CreditProgram.DescriptionMaxLength).IsRequired();
        builder.HasIndex(p => p.Name).IsUnique().HasDatabaseName("UX_CreditPrograms_Name");

        builder.HasData(CatalogSeed.CreditPrograms);
    }
}