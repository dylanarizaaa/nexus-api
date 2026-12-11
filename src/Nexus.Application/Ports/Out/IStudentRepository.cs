using Nexus.Domain.Students;

namespace Nexus.Application.Ports.Out;

/// <summary>Puerto de salida: persistencia del agregado <see cref="Student"/>.</summary>
public interface IStudentRepository
{
    /// <summary>Obtiene el estudiante con sus inscripciones, listo para modificarse.</summary>
    Task<Student?> GetByIdAsync(int studentId, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(Email email, int? excludingStudentId = null, CancellationToken cancellationToken = default);

    Task<bool> DocumentNumberExistsAsync(string documentNumber, int? excludingStudentId = null, CancellationToken cancellationToken = default);

    void Add(Student student);

    void Remove(Student student);
}