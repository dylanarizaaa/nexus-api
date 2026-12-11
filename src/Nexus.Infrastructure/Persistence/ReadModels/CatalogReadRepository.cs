using Microsoft.EntityFrameworkCore;
using Nexus.Application.Catalog;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;
using Nexus.Domain.Academics;

namespace Nexus.Infrastructure.Persistence.ReadModels;

internal sealed class CatalogReadRepository(NexusDbContext dbContext) : ICatalogReadRepository
{
    public async Task<IReadOnlyList<SubjectDto>> ListSubjectsAsync(CancellationToken cancellationToken = default)
    {
        var subjects = await (
                from s in dbContext.Subjects.AsNoTracking()
                join p in dbContext.Professors on s.ProfessorId equals p.Id
                orderby s.Code
                select new { s.Id, s.Code, s.Name, s.Credits, ProfessorId = p.Id, p.FirstName, p.LastName })
            .ToListAsync(cancellationToken);

        return subjects
            .Select(s => new SubjectDto(s.Id, s.Code, s.Name, s.Credits, new ProfessorSummaryDto(s.ProfessorId, $"{s.FirstName} {s.LastName}")))
            .ToList();
    }

    public async Task<IReadOnlyList<ProfessorDto>> ListProfessorsAsync(CancellationToken cancellationToken = default)
    {
        var professors = await dbContext.Professors.AsNoTracking()
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .Select(p => new { p.Id, p.FirstName, p.LastName })
            .ToListAsync(cancellationToken);

        var subjects = await dbContext.Subjects.AsNoTracking()
            .OrderBy(s => s.Code)
            .Select(s => new { s.Id, s.Code, s.Name, s.ProfessorId })
            .ToListAsync(cancellationToken);

        var subjectsByProfessor = subjects.ToLookup(s => s.ProfessorId, s => new SubjectSummaryDto(s.Id, s.Code, s.Name));

        return professors
            .Select(p => new ProfessorDto(p.Id, $"{p.FirstName} {p.LastName}", subjectsByProfessor[p.Id].ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<CreditProgramDto>> ListCreditProgramsAsync(CancellationToken cancellationToken = default)
    {
        var programs = await dbContext.CreditPrograms.AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, p.Name, p.Description })
            .ToListAsync(cancellationToken);

        return programs
            .Select(p => new CreditProgramDto(
                p.Id,
                p.Name,
                p.Description,
                AcademicRules.CreditsPerSubject,
                AcademicRules.MaxSubjectsPerStudent,
                AcademicRules.MaxCreditsPerStudent))
            .ToList();
    }
}