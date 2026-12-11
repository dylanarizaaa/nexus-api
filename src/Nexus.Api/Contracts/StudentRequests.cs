namespace Nexus.Api.Contracts;

// Contratos HTTP del adaptador REST. Se mantienen separados de los comandos de la aplicación
// para que el formato de la API pueda evolucionar sin afectar al núcleo.

/// <summary>Datos para el registro en línea de un estudiante.</summary>
/// <param name="FirstName">Nombres del estudiante.</param>
/// <param name="LastName">Apellidos del estudiante.</param>
/// <param name="DocumentNumber">Número de documento de identidad (único).</param>
/// <param name="Email">Correo electrónico (único).</param>
/// <param name="CreditProgramId">Programa de créditos al que se adhiere el estudiante.</param>
/// <param name="SubjectIds">Materias a inscribir (opcional, máximo 3 y sin repetir profesor).</param>
public sealed record RegisterStudentRequest(
    string? FirstName,
    string? LastName,
    string? DocumentNumber,
    string? Email,
    int? CreditProgramId,
    IReadOnlyCollection<int>? SubjectIds);

/// <summary>Datos personales y programa de créditos del estudiante.</summary>
/// <param name="FirstName">Nombres del estudiante.</param>
/// <param name="LastName">Apellidos del estudiante.</param>
/// <param name="DocumentNumber">Número de documento de identidad (único).</param>
/// <param name="Email">Correo electrónico (único).</param>
/// <param name="CreditProgramId">Programa de créditos al que se adhiere el estudiante.</param>
public sealed record UpdateStudentRequest(
    string? FirstName,
    string? LastName,
    string? DocumentNumber,
    string? Email,
    int? CreditProgramId);

/// <summary>Selección completa de materias del estudiante.</summary>
/// <param name="SubjectIds">Materias seleccionadas (máximo 3, sin repetir profesor). Vacía para retirar todas.</param>
public sealed record SelectSubjectsRequest(IReadOnlyCollection<int>? SubjectIds);