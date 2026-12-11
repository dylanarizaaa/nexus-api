namespace Nexus.Application.Enrollments;

/// <summary>Reemplaza la selección de materias del estudiante (máximo 3, sin repetir profesor).</summary>
public sealed record SelectSubjectsCommand(int StudentId, IReadOnlyCollection<int>? SubjectIds);