using Microsoft.EntityFrameworkCore;
using Nexus.Application.Ports.Out;
using Nexus.Domain.Academics;

namespace Nexus.Infrastructure.Persistence.Repositories;

internal sealed class SubjectRepository(NexusDbContext dbContext) : ISubjectRepository
{
    public Task<Subject?> GetByIdAsync(int subjectId, CancellationToken cancellationToken = default) =>
        dbContext.Subjects.AsNoTracking().SingleOrDefaultAsync(s => s.Id == subjectId, cancellationToken);

    public async Task<IReadOnlyList<Subject>> GetByIdsAsync(IReadOnlyCollection<int> subjectIds, CancellationToken cancellationToken = default)
    {
        var ids = subjectIds.ToArray();
        return await dbContext.Subjects.AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .ToListAsync(cancellationToken);
    }
}