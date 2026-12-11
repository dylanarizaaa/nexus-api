using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nexus.Domain.Academics;
using Nexus.Domain.Students;

namespace Nexus.Infrastructure.Persistence.Configurations;

internal sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    /// <summary>
    /// Token de concurrencia optimista (propiedad sombra, el dominio no lo conoce). Se incrementa en
    /// cada modificación del estudiante, incluidas las de sus inscripciones, de modo que dos peticiones
    /// simultáneas no puedan saltarse la regla de máximo 3 materias.
    /// </summary>
    public const string VersionProperty = "Version";

    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.Id).HasName("PK_Students");
        builder.Property(s => s.Id).ValueGeneratedOnAdd();

        builder.Property(s => s.FirstName).HasMaxLength(Student.NameMaxLength).IsRequired();
        builder.Property(s => s.LastName).HasMaxLength(Student.NameMaxLength).IsRequired();
        builder.Property(s => s.DocumentNumber).HasMaxLength(Student.DocumentNumberMaxLength).IsRequired();
        builder.Property(s => s.Email)
            .HasConversion(email => email.Value, value => Email.Create(value))
            .HasMaxLength(Email.MaxLength)
            .IsRequired();
        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.UpdatedAt).IsRequired();
        builder.Property<int>(VersionProperty).IsConcurrencyToken().IsRequired();
        builder.Ignore(s => s.FullName);

        builder.HasIndex(s => s.Email).IsUnique().HasDatabaseName("UX_Students_Email");
        builder.HasIndex(s => s.DocumentNumber).IsUnique().HasDatabaseName("UX_Students_DocumentNumber");
        builder.HasIndex(s => new { s.LastName, s.FirstName }).HasDatabaseName("IX_Students_Name");

        builder.HasOne<CreditProgram>()
            .WithMany()
            .HasForeignKey(s => s.CreditProgramId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Students_CreditPrograms");
        builder.HasIndex(s => s.CreditProgramId).HasDatabaseName("IX_Students_CreditProgramId");

        builder.HasMany(s => s.Enrollments)
            .WithOne()
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_Enrollments_Students");
        builder.Navigation(s => s.Enrollments)
            .HasField("_enrollments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}