using Nexus.Domain.Academics;
using Nexus.Domain.Common;

namespace Nexus.Domain.Students;

/// <summary>
/// Raíz del agregado de registro: datos del estudiante, programa de créditos al que se adhiere
/// y materias inscritas. Todas las reglas de inscripción se validan aquí.
/// </summary>
public sealed class Student
{
    public const int NameMaxLength = 100;
    public const int DocumentNumberMaxLength = 20;

    private readonly List<Enrollment> _enrollments = [];

    private Student()
    {
        // Requerido por EF Core.
    }

    private Student(string firstName, string lastName, string documentNumber, Email email, int creditProgramId, DateTime registeredAt)
    {
        SetProfile(firstName, lastName, documentNumber, email, creditProgramId);
        CreatedAt = registeredAt;
        UpdatedAt = registeredAt;
    }

    public int Id { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string DocumentNumber { get; private set; } = string.Empty;

    public Email Email { get; private set; } = null!;

    public int CreditProgramId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();

    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Registro en línea de un estudiante en un programa de créditos (reglas 1 y 2).</summary>
    public static Student Register(
        string firstName,
        string lastName,
        string documentNumber,
        Email email,
        int creditProgramId,
        DateTime registeredAt) =>
        new(firstName, lastName, documentNumber, email, creditProgramId, registeredAt);

    public void UpdateProfile(
        string firstName,
        string lastName,
        string documentNumber,
        Email email,
        int creditProgramId,
        DateTime updatedAt)
    {
        SetProfile(firstName, lastName, documentNumber, email, creditProgramId);
        Touch(updatedAt);
    }

    public bool IsEnrolledIn(int subjectId) => _enrollments.Exists(e => e.SubjectId == subjectId);

    /// <summary>
    /// Inscribe una materia validando el máximo de materias (regla 5) y que no se repita profesor (regla 7).
    /// </summary>
    public void EnrollIn(Subject subject, DateTime enrolledAt)
    {
        ArgumentNullException.ThrowIfNull(subject);

        if (IsEnrolledIn(subject.Id))
        {
            throw StudentErrors.AlreadyEnrolled(subject.Name);
        }

        if (_enrollments.Count >= AcademicRules.MaxSubjectsPerStudent)
        {
            throw StudentErrors.MaxSubjectsExceeded();
        }

        if (_enrollments.Exists(e => e.ProfessorId == subject.ProfessorId))
        {
            throw StudentErrors.SameProfessor(subject.Name);
        }

        _enrollments.Add(new Enrollment(subject, enrolledAt));
        Touch(enrolledAt);
    }

    /// <summary>
    /// Reemplaza la selección completa de materias. La nueva selección se valida como un todo,
    /// lo que permite, por ejemplo, cambiar una materia por otra del mismo profesor en una sola operación.
    /// </summary>
    public void ReplaceSubjects(IReadOnlyCollection<Subject> subjects, DateTime changedAt)
    {
        ArgumentNullException.ThrowIfNull(subjects);
        EnsureValidSelection(subjects);

        var selectedIds = subjects.Select(s => s.Id).ToHashSet();
        _enrollments.RemoveAll(e => !selectedIds.Contains(e.SubjectId));

        foreach (var subject in subjects.Where(s => !IsEnrolledIn(s.Id)))
        {
            _enrollments.Add(new Enrollment(subject, changedAt));
        }

        Touch(changedAt);
    }

    public void Unenroll(int subjectId, DateTime changedAt)
    {
        var enrollment = _enrollments.Find(e => e.SubjectId == subjectId)
            ?? throw StudentErrors.NotEnrolled(subjectId);

        _enrollments.Remove(enrollment);
        Touch(changedAt);
    }

    private static void EnsureValidSelection(IReadOnlyCollection<Subject> subjects)
    {
        if (subjects.Select(s => s.Id).Distinct().Count() != subjects.Count)
        {
            throw StudentErrors.DuplicateSubjects();
        }

        if (subjects.Count > AcademicRules.MaxSubjectsPerStudent)
        {
            throw StudentErrors.MaxSubjectsExceeded();
        }

        var sameProfessor = subjects
            .GroupBy(s => s.ProfessorId)
            .FirstOrDefault(group => group.Count() > 1)
            ?.ToArray();

        if (sameProfessor is not null)
        {
            throw StudentErrors.SameProfessor(sameProfessor[0].Name, sameProfessor[1].Name);
        }
    }

    private void SetProfile(string firstName, string lastName, string documentNumber, Email email, int creditProgramId)
    {
        ArgumentNullException.ThrowIfNull(email);

        FirstName = Guard.RequiredText(firstName, NameMaxLength, StudentErrors.InvalidNameCode, "nombres");
        LastName = Guard.RequiredText(lastName, NameMaxLength, StudentErrors.InvalidNameCode, "apellidos");
        DocumentNumber = Guard.RequiredText(documentNumber, DocumentNumberMaxLength, StudentErrors.InvalidDocumentCode, "número de documento");
        Email = email;
        CreditProgramId = Guard.PositiveId(creditProgramId, StudentErrors.InvalidProgramCode, "programa de créditos");
    }

    private void Touch(DateTime changedAt) => UpdatedAt = changedAt;
}