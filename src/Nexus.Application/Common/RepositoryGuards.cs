using Nexus.Application.Common.Exceptions;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;
using Nexus.Domain.Academics;
using Nexus.Domain.Students;

namespace Nexus.Application.Common;

/// <summary>
/// Comprobaciones contra los puertos de salida compartidas por varios casos de uso.
/// </summary>
internal static class RepositoryGuards
{
    public const string SubjectIdsField = "SubjectIds";
    public const string CreditProgramIdField = "CreditProgramId";

    /// <summary>
    /// Carga las materias solicitadas conservando el orden (y posibles repetidos, que el dominio rechaza).
    /// Lanza un error de validación si alguna materia no existe.
    /// </summary>
    public static async Task<IReadOnlyList<Subject>> GetExistingSubjectsAsync(
        this ISubjectRepository subjects,
        IReadOnlyCollection<int> subjectIds,
        CancellationToken cancellationToken)
    {
        if (subjectIds.Count == 0)
        {
            return [];
        }

        var distinctIds = subjectIds.Distinct().ToArray();
        var found = (await subjects.GetByIdsAsync(distinctIds, cancellationToken)).ToDictionary(s => s.Id);
        var missing = distinctIds.Where(id => !found.ContainsKey(id)).Order().ToArray();

        if (missing.Length > 0)
        {
            throw ValidationFailedException.For(
                SubjectIdsField,
                $"No existen materias con id: {string.Join(", ", missing)}.");
        }

        return subjectIds.Select(id => found[id]).ToList();
    }

    public static async Task EnsureExistsAsync(
        this ICreditProgramRepository programs,
        int creditProgramId,
        CancellationToken cancellationToken)
    {
        if (!await programs.ExistsAsync(creditProgramId, cancellationToken))
        {
            throw ValidationFailedException.For(
                CreditProgramIdField,
                $"No existe un programa de créditos con id {creditProgramId}.");
        }
    }

    public static async Task EnsureUniqueAsync(
        this IStudentRepository students,
        Email email,
        string documentNumber,
        int? excludingStudentId,
        CancellationToken cancellationToken)
    {
        if (await students.EmailExistsAsync(email, excludingStudentId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un estudiante registrado con el correo '{email}'.");
        }

        if (await students.DocumentNumberExistsAsync(documentNumber.Trim(), excludingStudentId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un estudiante registrado con el documento '{documentNumber.Trim()}'.");
        }
    }

    public static async Task<Student> GetRequiredAsync(
        this IStudentRepository students,
        int studentId,
        CancellationToken cancellationToken) =>
        await students.GetByIdAsync(studentId, cancellationToken) ?? throw NotFoundException.Student(studentId);

    public static async Task<StudentDetailsDto> GetRequiredDetailsAsync(
        this IStudentReadRepository reads,
        int studentId,
        CancellationToken cancellationToken) =>
        await reads.GetDetailsAsync(studentId, cancellationToken) ?? throw NotFoundException.Student(studentId);
}