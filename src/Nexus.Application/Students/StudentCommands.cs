namespace Nexus.Application.Students;

/// <summary>Registro en línea de un estudiante. Las materias son opcionales en el registro.</summary>
public sealed record RegisterStudentCommand(
    string FirstName,
    string LastName,
    string DocumentNumber,
    string Email,
    int CreditProgramId,
    IReadOnlyCollection<int>? SubjectIds = null);

/// <summary>Actualización de los datos personales y del programa de créditos.</summary>
public sealed record UpdateStudentCommand(
    int StudentId,
    string FirstName,
    string LastName,
    string DocumentNumber,
    string Email,
    int CreditProgramId);

/// <summary>Consulta paginada de los registros de los estudiantes.</summary>
public sealed record ListStudentRegistrationsQuery(int Page = 1, int PageSize = 20, string? Search = null)
{
    public const int MaxPageSize = 100;
    public const int SearchMaxLength = 100;
}