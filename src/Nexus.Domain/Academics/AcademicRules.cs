namespace Nexus.Domain.Academics;

/// <summary>
/// Reglas del programa de créditos definidas en el requerimiento.
/// </summary>
public static class AcademicRules
{
    /// <summary>Regla 4: cada materia equivale a 3 créditos.</summary>
    public const int CreditsPerSubject = 3;

    /// <summary>Regla 5: el estudiante solo puede seleccionar 3 materias.</summary>
    public const int MaxSubjectsPerStudent = 3;

    /// <summary>Créditos máximos que puede acumular un estudiante (3 materias x 3 créditos).</summary>
    public const int MaxCreditsPerStudent = CreditsPerSubject * MaxSubjectsPerStudent;

    /// <summary>Regla 3: existen 10 materias.</summary>
    public const int TotalSubjects = 10;

    /// <summary>Regla 6: hay 5 profesores...</summary>
    public const int TotalProfessors = 5;

    /// <summary>Regla 6: ...que dictan 2 materias cada uno.</summary>
    public const int SubjectsPerProfessor = 2;
}