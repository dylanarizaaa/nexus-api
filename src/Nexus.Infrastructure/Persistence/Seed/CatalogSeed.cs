namespace Nexus.Infrastructure.Persistence.Seed;

/// <summary>
/// Datos de referencia del requerimiento: 1 programa de créditos, 5 profesores y 10 materias
/// (2 por profesor, 3 créditos cada una). Deben coincidir con <c>database/*/02_seed.sql</c>.
/// </summary>
internal static class CatalogSeed
{
    public static readonly object[] CreditPrograms =
    [
        new
        {
            Id = 1,
            Name = "Programa de Créditos Académicos",
            Description = "Programa por créditos: cada materia equivale a 3 créditos y el estudiante puede inscribir hasta 3 materias (9 créditos), sin repetir profesor.",
        },
    ];

    public static readonly object[] Professors =
    [
        new { Id = 1, FirstName = "Carlos", LastName = "Ramírez" },
        new { Id = 2, FirstName = "Laura", LastName = "Gómez" },
        new { Id = 3, FirstName = "Andrés", LastName = "Torres" },
        new { Id = 4, FirstName = "María", LastName = "Fernández" },
        new { Id = 5, FirstName = "Jorge", LastName = "Herrera" },
    ];

    public static readonly object[] Subjects =
    [
        new { Id = 1, Code = "MAT101", Name = "Cálculo Diferencial", Credits = 3, ProfessorId = 1 },
        new { Id = 2, Code = "MAT102", Name = "Álgebra Lineal", Credits = 3, ProfessorId = 1 },
        new { Id = 3, Code = "PRG101", Name = "Fundamentos de Programación", Credits = 3, ProfessorId = 2 },
        new { Id = 4, Code = "PRG201", Name = "Estructuras de Datos", Credits = 3, ProfessorId = 2 },
        new { Id = 5, Code = "BDD101", Name = "Bases de Datos", Credits = 3, ProfessorId = 3 },
        new { Id = 6, Code = "ING201", Name = "Ingeniería de Software", Credits = 3, ProfessorId = 3 },
        new { Id = 7, Code = "FIS101", Name = "Física Mecánica", Credits = 3, ProfessorId = 4 },
        new { Id = 8, Code = "EST101", Name = "Probabilidad y Estadística", Credits = 3, ProfessorId = 4 },
        new { Id = 9, Code = "RED101", Name = "Redes de Computadores", Credits = 3, ProfessorId = 5 },
        new { Id = 10, Code = "SOP101", Name = "Sistemas Operativos", Credits = 3, ProfessorId = 5 },
    ];
}