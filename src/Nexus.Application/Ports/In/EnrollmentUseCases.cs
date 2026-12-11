using Nexus.Application.Enrollments;
using Nexus.Application.Students;

namespace Nexus.Application.Ports.In;

/// <summary>Selecciona (reemplaza) las materias del estudiante: reglas 5 y 7.</summary>
public interface ISelectSubjectsUseCase
{
    Task<StudentDetailsDto> ExecuteAsync(SelectSubjectsCommand command, CancellationToken cancellationToken = default);
}

/// <summary>Inscribe una materia adicional: reglas 5 y 7.</summary>
public interface IEnrollInSubjectUseCase
{
    Task<StudentDetailsDto> ExecuteAsync(int studentId, int subjectId, CancellationToken cancellationToken = default);
}

/// <summary>Retira una materia inscrita.</summary>
public interface IDropSubjectUseCase
{
    Task<StudentDetailsDto> ExecuteAsync(int studentId, int subjectId, CancellationToken cancellationToken = default);
}