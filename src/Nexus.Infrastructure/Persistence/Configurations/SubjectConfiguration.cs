using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Academics;
using Nexus.Infrastructure.Persistence.Seed;

namespace Nexus.Infrastructure.Persistence.Configurations;

internal sealed class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        // Regla 4 reforzada en base de datos: cada materia vale exactamente 3 créditos.
        builder.ToTable("Subjects", table =>
            table.HasCheckConstraint("CK_Subjects_Credits", $"Credits = {AcademicRules.CreditsPerSubject}"));

        builder.HasKey(s => s.Id).HasName("PK_Subjects");
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Code).HasMaxLength(Subject.CodeMaxLength).IsRequired();
        builder.Property(s => s.Name).HasMaxLength(Subject.NameMaxLength).IsRequired();
        builder.Property(s => s.Credits).IsRequired();
        builder.HasIndex(s => s.Code).IsUnique().HasDatabaseName("UX_Subjects_Code");

        // Clave alterna (Id, ProfessorId): la referencia la FK compuesta de Enrollments para
        // garantizar que el profesor guardado en cada inscripción es el que dicta la materia.
        builder.HasAlternateKey(s => new { s.Id, s.ProfessorId }).HasName("AK_Subjects_Id_ProfessorId");

        builder.HasOne<Professor>()
            .WithMany()
            .HasForeignKey(s => s.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Subjects_Professors");
        builder.HasIndex(s => s.ProfessorId).HasDatabaseName("IX_Subjects_ProfessorId");

        builder.HasData(CatalogSeed.Subjects);
    }
}