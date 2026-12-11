using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Academics;
using Nexus.Domain.Students;

namespace Nexus.Infrastructure.Persistence.Configurations;

internal sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");

        builder.HasKey(e => new { e.StudentId, e.SubjectId }).HasName("PK_Enrollments");
        builder.Property(e => e.EnrolledAt).IsRequired();

        // FK compuesta hacia (Subjects.Id, Subjects.ProfessorId): el ProfessorId de la inscripción
        // siempre corresponde al profesor real de la materia.
        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(e => new { e.SubjectId, e.ProfessorId })
            .HasPrincipalKey(s => new { s.Id, s.ProfessorId })
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Enrollments_Subjects");
        builder.HasIndex(e => new { e.SubjectId, e.ProfessorId }).HasDatabaseName("IX_Enrollments_SubjectId_ProfessorId");

        // Regla 7 reforzada en base de datos: un estudiante no puede tener dos clases con el mismo profesor.
        builder.HasIndex(e => new { e.StudentId, e.ProfessorId })
            .IsUnique()
            .HasDatabaseName("UX_Enrollments_StudentId_ProfessorId");
    }
}