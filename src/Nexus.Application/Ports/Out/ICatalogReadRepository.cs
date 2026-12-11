using Nexus.Application.Catalog;

namespace Nexus.Application.Ports.Out;

/// <summary>Puerto de salida de lectura para el catálogo académico (materias, profesores y programas).</summary>
public interface ICatalogReadRepository
{
    Task<IReadOnlyList<SubjectDto>> ListSubjectsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProfessorDto>> ListProfessorsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CreditProgramDto>> ListCreditProgramsAsync(CancellationToken cancellationToken = default);
}