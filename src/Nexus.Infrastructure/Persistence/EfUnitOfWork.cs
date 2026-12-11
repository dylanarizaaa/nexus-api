using Microsoft.EntityFrameworkCore;
using Nexus.Application.Common.Exceptions;
using Nexus.Application.Ports.Out;

namespace Nexus.Infrastructure.Persistence;

/// <summary>
/// Adaptador de <see cref="IUnitOfWork"/>. Traduce las excepciones de EF Core a excepciones
/// de la aplicación para que el núcleo no dependa de la tecnología de persistencia.
/// </summary>
internal sealed class EfUnitOfWork(NexusDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictException(
                "El registro fue modificado por otra operación al mismo tiempo. Consulta los datos actualizados e inténtalo de nuevo.",
                exception);
        }
        catch (DbUpdateException exception)
        {
            throw new ConflictException(
                "La operación viola una restricción de integridad de los datos (registro duplicado o materias con el mismo profesor).",
                exception);
        }
    }
}