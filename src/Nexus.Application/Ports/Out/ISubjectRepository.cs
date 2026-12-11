using Nexus.Domain.Academics;

namespace Nexus.Application.Ports.Out;

/// <summary>Puerto de salida: lectura de materias para aplicar las reglas de inscripción.</summary>
public interface ISubjectRepository
{
    Task<Subject?> GetByIdAsync(int subjectId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Subject>> GetByIdsAsync(IReadOnlyCollection<int> subjectIds, CancellationToken cancellationToken = default);
}