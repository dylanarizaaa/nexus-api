namespace Nexus.Application.Common.Exceptions;

/// <summary>El recurso solicitado no existe.</summary>
public sealed class NotFoundException(string message) : Exception(message)
{
    public static NotFoundException Student(int studentId) =>
        new($"No existe un estudiante con id {studentId}.");

    public static NotFoundException Subject(int subjectId) =>
        new($"No existe una materia con id {subjectId}.");

    public static NotFoundException Enrollment(int studentId, int subjectId) =>
        new($"El estudiante {studentId} no está inscrito en la materia {subjectId}.");
}