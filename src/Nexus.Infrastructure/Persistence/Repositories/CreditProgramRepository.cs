using Microsoft.EntityFrameworkCore;
using Nexus.Application.Ports.Out;

namespace Nexus.Infrastructure.Persistence.Repositories;

internal sealed class CreditProgramRepository(NexusDbContext dbContext) : ICreditProgramRepository
{
    public Task<bool> ExistsAsync(int creditProgramId, CancellationToken cancellationToken = default) =>
        dbContext.CreditPrograms.AnyAsync(p => p.Id == creditProgramId, cancellationToken);
}