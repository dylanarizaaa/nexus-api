using Nexus.Domain.Common;

namespace Nexus.Domain.Academics;

/// <summary>
/// Profesor que dicta materias del programa (regla 6).
/// </summary>
public sealed class Professor
{
    public const int NameMaxLength = 100;

    private Professor()
    {
        // Requerido por EF Core.
    }

    public Professor(int id, string firstName, string lastName)
    {
        Id = Guard.PositiveId(id, "professor.invalid_id", "id");
        FirstName = Guard.RequiredText(firstName, NameMaxLength, "professor.invalid_name", "nombres");
        LastName = Guard.RequiredText(lastName, NameMaxLength, "professor.invalid_name", "apellidos");
    }

    public int Id { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";
}