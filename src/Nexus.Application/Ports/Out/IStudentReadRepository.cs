using Nexus.Application.Common.Pagination;
using Nexus.Application.Students;

namespace Nexus.Application.Ports.Out;

/// <summary>
/// Puerto de salida de lectura (CQRS ligero): proyecciones optimizadas para las consultas,
/// sin pasar por el modelo de dominio.
/// </summary>
public interface IStudentReadRepository
{
    Task<StudentDetailsDto?> GetDetailsAsync(int studentId, CancellationToken cancellationToken = default);

    Task<PagedResult<StudentRegistrationDto>> ListRegistrationsAsync(ListStudentRegistrationsQuery query, CancellationToken cancellationToken = default);

    /// <summary>Devuelve <c>null</c> si el estudiante no existe.</summary>
    Task<StudentClassmatesDto?> GetClassmatesAsync(int studentId, CancellationToken cancellationToken = default);
}