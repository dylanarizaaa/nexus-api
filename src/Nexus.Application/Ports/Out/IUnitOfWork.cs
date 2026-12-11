namespace Nexus.Application.Ports.Out;

/// <summary>
/// Puerto de salida: confirma de forma atómica los cambios realizados sobre los agregados.
/// </summary>
/// <remarks>
/// Las implementaciones deben traducir los conflictos de concurrencia o de integridad
/// a <see cref="Common.Exceptions.ConflictException"/>.
/// </remarks>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}