using Nexus.Application.Students;

namespace Nexus.Application.Catalog;

public sealed record SubjectDto(int Id, string Code, string Name, int Credits, ProfessorSummaryDto Professor);

public sealed record SubjectSummaryDto(int Id, string Code, string Name);

public sealed record ProfessorDto(int Id, string FullName, IReadOnlyList<SubjectSummaryDto> Subjects);

/// <summary>Programa de créditos junto con las reglas de inscripción que aplica.</summary>
public sealed record CreditProgramDto(
    int Id,
    string Name,
    string Description,
    int CreditsPerSubject,
    int MaxSubjectsPerStudent,
    int MaxCreditsPerStudent);