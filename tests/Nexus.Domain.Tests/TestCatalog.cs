using Nexus.Domain.Academics;
using Nexus.Domain.Students;

namespace Nexus.Domain.Tests;

/// <summary>
/// Catálogo de prueba equivalente al sembrado: materia N la dicta el profesor (N + 1) / 2,
/// es decir 1-2 → profesor 1, 3-4 → profesor 2, ... 9-10 → profesor 5.
/// </summary>
internal static class TestCatalog
{
    public static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    public static Subject Subject(int id) => new(id, $"SUB{id:000}", $"Materia {id}", professorId: (id + 1) / 2);

    public static IReadOnlyCollection<Subject> Subjects(params int[] ids) => ids.Select(Subject).ToList();

    public static Student NewStudent(string email = "ana.perez@example.com") =>
        Student.Register("Ana", "Pérez", "1012345678", Email.Create(email), creditProgramId: 1, Now);
}