using Nexus.Application.Common.Pagination;
using Nexus.Application.Students;

namespace Nexus.Application.Ports.In;

// Puertos de entrada (driving ports): lo que el hexágono ofrece a los adaptadores primarios
// (API REST, CLI, mensajería...). Cada caso de uso es una interfaz con una única responsabilidad.

/// <summary>Regla 1: registro en línea del estudiante en un programa de créditos.</summary>
public interface IRegisterStudentUseCase
{
    Task<StudentDetailsDto> ExecuteAsync(RegisterStudentCommand command, CancellationToken cancellationToken = default);
}

public interface IGetStudentUseCase
{
    Task<StudentDetailsDto> ExecuteAsync(int studentId, CancellationToken cancellationToken = default);
}

public interface IUpdateStudentUseCase
{
    Task<StudentDetailsDto> ExecuteAsync(UpdateStudentCommand command, CancellationToken cancellationToken = default);
}

public interface IDeleteStudentUseCase
{
    Task ExecuteAsync(int studentId, CancellationToken cancellationToken = default);
}

/// <summary>Regla 8: cada estudiante puede ver en línea los registros de otros estudiantes.</summary>
public interface IListStudentRegistrationsUseCase
{
    Task<PagedResult<StudentRegistrationDto>> ExecuteAsync(ListStudentRegistrationsQuery query, CancellationToken cancellationToken = default);
}

/// <summary>Regla 9: nombres de los alumnos con quienes el estudiante comparte cada clase.</summary>
public interface IGetClassmatesUseCase
{
    Task<StudentClassmatesDto> ExecuteAsync(int studentId, CancellationToken cancellationToken = default);
}