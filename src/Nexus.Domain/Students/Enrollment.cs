using Nexus.Domain.Academics;

namespace Nexus.Domain.Students;

/// <summary>
/// Inscripción de un estudiante en una materia. Forma parte del agregado <see cref="Student"/>
/// y solo puede crearse a través de él para garantizar las reglas de inscripción.
/// </summary>
/// <remarks>
/// Guarda también el profesor de la materia: es lo que permite verificar la regla 7
/// ("el estudiante no podrá tener clases con el mismo profesor") tanto en el dominio
/// como con un índice único en base de datos.
/// </remarks>
public sealed class Enrollment
{
    private Enrollment()
    {
        // Requerido por EF Core.
    }

    internal Enrollment(Subject subject, DateTime enrolledAt)
    {
        SubjectId = subject.Id;
        ProfessorId = subject.ProfessorId;
        EnrolledAt = enrolledAt;
    }

    public int StudentId { get; private set; }

    public int SubjectId { get; private set; }

    public int ProfessorId { get; private set; }

    public DateTime EnrolledAt { get; private set; }
}