namespace Nexus.Application.Ports.Out;

/// <summary>Puerto de salida: programas de créditos.</summary>
public interface ICreditProgramRepository
{
    Task<bool> ExistsAsync(int creditProgramId, CancellationToken cancellationToken = default);
}