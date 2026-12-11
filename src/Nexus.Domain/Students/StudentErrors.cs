using Nexus.Domain.Academics;
using Nexus.Domain.Common;

namespace Nexus.Domain.Students;

/// <summary>
/// Catálogo de errores de negocio del agregado <see cref="Student"/>.
/// </summary>
public static class StudentErrors
{
    public const string InvalidNameCode = "student.invalid_name";
    public const string InvalidDocumentCode = "student.invalid_document";
    public const string InvalidEmailCode = "student.invalid_email";
    public const string InvalidProgramCode = "student.invalid_program";
    public const string MaxSubjectsExceededCode = "student.max_subjects_exceeded";
    public const string SameProfessorCode = "student.same_professor";
    public const string AlreadyEnrolledCode = "student.already_enrolled";
    public const string DuplicateSubjectsCode = "student.duplicate_subjects";
    public const string NotEnrolledCode = "student.not_enrolled";

    public static DomainException InvalidEmail() =>
        new(InvalidEmailCode, "El correo electrónico no tiene un formato válido.");

    public static DomainException MaxSubjectsExceeded() =>
        new(
            MaxSubjectsExceededCode,
            $"Un estudiante solo puede inscribir {AcademicRules.MaxSubjectsPerStudent} materias " +
            $"({AcademicRules.MaxCreditsPerStudent} créditos).");

    public static DomainException SameProfessor(string subjectName) =>
        new(
            SameProfessorCode,
            $"No es posible inscribir '{subjectName}': el estudiante ya tiene clases con el profesor que la dicta.");

    public static DomainException SameProfessor(string firstSubjectName, string secondSubjectName) =>
        new(
            SameProfessorCode,
            $"Las materias '{firstSubjectName}' y '{secondSubjectName}' las dicta el mismo profesor; " +
            "un estudiante no puede tener clases con el mismo profesor.");

    public static DomainException AlreadyEnrolled(string subjectName) =>
        new(AlreadyEnrolledCode, $"El estudiante ya está inscrito en '{subjectName}'.");

    public static DomainException DuplicateSubjects() =>
        new(DuplicateSubjectsCode, "La selección contiene materias repetidas.");

    public static DomainException NotEnrolled(int subjectId) =>
        new(NotEnrolledCode, $"El estudiante no está inscrito en la materia {subjectId}.");
}