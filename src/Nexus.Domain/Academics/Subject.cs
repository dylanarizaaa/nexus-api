using Nexus.Domain.Common;

namespace Nexus.Domain.Academics;

/// <summary>
/// Materia del programa. Cada materia vale <see cref="AcademicRules.CreditsPerSubject"/> créditos
/// y es dictada por un único profesor.
/// </summary>
public sealed class Subject
{
    public const int CodeMaxLength = 10;
    public const int NameMaxLength = 100;

    private Subject()
    {
        // Requerido por EF Core.
    }

    public Subject(int id, string code, string name, int professorId)
    {
        Id = Guard.PositiveId(id, "subject.invalid_id", "id");
        Code = Guard.RequiredText(code, CodeMaxLength, "subject.invalid_code", "código").ToUpperInvariant();
        Name = Guard.RequiredText(name, NameMaxLength, "subject.invalid_name", "nombre");
        ProfessorId = Guard.PositiveId(professorId, "subject.invalid_professor", "profesor");
        Credits = AcademicRules.CreditsPerSubject;
    }

    public int Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public int Credits { get; private set; }

    public int ProfessorId { get; private set; }
}