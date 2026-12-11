namespace Nexus.Application.Students;

/// <summary>Detalle completo de un estudiante (datos personales + materias inscritas).</summary>
public sealed record StudentDetailsDto(
    int Id,
    string FirstName,
    string LastName,
    string FullName,
    string DocumentNumber,
    string Email,
    CreditProgramSummaryDto Program,
    IReadOnlyList<EnrolledSubjectDto> Subjects,
    int TotalCredits,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public sealed record CreditProgramSummaryDto(int Id, string Name);

public sealed record ProfessorSummaryDto(int Id, string FullName);

public sealed record EnrolledSubjectDto(
    int Id,
    string Code,
    string Name,
    int Credits,
    ProfessorSummaryDto Professor,
    DateTime EnrolledAt);

/// <summary>
/// Registro público de un estudiante (regla 8): visible para los demás estudiantes,
/// por eso no incluye datos personales como correo o documento.
/// </summary>
public sealed record StudentRegistrationDto(
    int Id,
    string FullName,
    string ProgramName,
    IReadOnlyList<RegisteredSubjectDto> Subjects,
    int TotalCredits);

public sealed record RegisteredSubjectDto(int Id, string Code, string Name, int Credits, string ProfessorName);

/// <summary>Compañeros de clase del estudiante, agrupados por materia (regla 9).</summary>
public sealed record StudentClassmatesDto(
    int StudentId,
    string StudentName,
    IReadOnlyList<ClassmatesBySubjectDto> Classes);

/// <summary>Solo se expone el nombre de los compañeros, como exige la regla 9.</summary>
public sealed record ClassmatesBySubjectDto(
    int SubjectId,
    string SubjectCode,
    string SubjectName,
    string ProfessorName,
    IReadOnlyList<string> Classmates);