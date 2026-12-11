using Microsoft.EntityFrameworkCore;
using Nexus.Application.Common.Pagination;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;

namespace Nexus.Infrastructure.Persistence.ReadModels;

/// <summary>
/// Consultas de solo lectura proyectadas directamente a DTOs (sin seguimiento de cambios).
/// </summary>
internal sealed class StudentReadRepository(NexusDbContext dbContext) : IStudentReadRepository
{
    public async Task<StudentDetailsDto?> GetDetailsAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await (
                from s in dbContext.Students.AsNoTracking()
                join p in dbContext.CreditPrograms on s.CreditProgramId equals p.Id
                where s.Id == studentId
                select new
                {
                    s.Id,
                    s.FirstName,
                    s.LastName,
                    s.DocumentNumber,
                    s.Email,
                    s.CreatedAt,
                    s.UpdatedAt,
                    ProgramId = p.Id,
                    ProgramName = p.Name,
                })
            .SingleOrDefaultAsync(cancellationToken);

        if (student is null)
        {
            return null;
        }

        var subjects = await (
                from e in dbContext.Enrollments.AsNoTracking()
                join sub in dbContext.Subjects on e.SubjectId equals sub.Id
                join prof in dbContext.Professors on sub.ProfessorId equals prof.Id
                where e.StudentId == studentId
                orderby sub.Code
                select new { sub.Id, sub.Code, sub.Name, sub.Credits, ProfessorId = prof.Id, prof.FirstName, prof.LastName, e.EnrolledAt })
            .ToListAsync(cancellationToken);

        return new StudentDetailsDto(
            student.Id,
            student.FirstName,
            student.LastName,
            $"{student.FirstName} {student.LastName}",
            student.DocumentNumber,
            student.Email.Value,
            new CreditProgramSummaryDto(student.ProgramId, student.ProgramName),
            subjects
                .Select(x => new EnrolledSubjectDto(
                    x.Id,
                    x.Code,
                    x.Name,
                    x.Credits,
                    new ProfessorSummaryDto(x.ProfessorId, $"{x.FirstName} {x.LastName}"),
                    x.EnrolledAt))
                .ToList(),
            subjects.Sum(x => x.Credits),
            student.CreatedAt,
            student.UpdatedAt);
    }

    public async Task<PagedResult<StudentRegistrationDto>> ListRegistrationsAsync(
        ListStudentRegistrationsQuery query,
        CancellationToken cancellationToken = default)
    {
        var students = dbContext.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search;
            students = students.Where(s => (s.FirstName + " " + s.LastName).Contains(term));
        }

        var totalCount = await students.CountAsync(cancellationToken);

        var page = await (
                from s in students
                join p in dbContext.CreditPrograms on s.CreditProgramId equals p.Id
                orderby s.LastName, s.FirstName, s.Id
                select new { s.Id, s.FirstName, s.LastName, ProgramName = p.Name })
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var studentIds = page.Select(s => s.Id).ToArray();

        var subjects = studentIds.Length == 0
            ? []
            : await (
                    from e in dbContext.Enrollments.AsNoTracking()
                    join sub in dbContext.Subjects on e.SubjectId equals sub.Id
                    join prof in dbContext.Professors on sub.ProfessorId equals prof.Id
                    where studentIds.Contains(e.StudentId)
                    select new { e.StudentId, sub.Id, sub.Code, sub.Name, sub.Credits, prof.FirstName, prof.LastName })
                .ToListAsync(cancellationToken);

        var subjectsByStudent = subjects.ToLookup(x => x.StudentId);

        var items = page
            .Select(s =>
            {
                var enrolled = subjectsByStudent[s.Id].OrderBy(x => x.Code, StringComparer.Ordinal).ToList();
                return new StudentRegistrationDto(
                    s.Id,
                    $"{s.FirstName} {s.LastName}",
                    s.ProgramName,
                    enrolled.Select(x => new RegisteredSubjectDto(x.Id, x.Code, x.Name, x.Credits, $"{x.FirstName} {x.LastName}")).ToList(),
                    enrolled.Sum(x => x.Credits));
            })
            .ToList();

        return new PagedResult<StudentRegistrationDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<StudentClassmatesDto?> GetClassmatesAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await dbContext.Students.AsNoTracking()
            .Where(s => s.Id == studentId)
            .Select(s => new { s.Id, s.FirstName, s.LastName })
            .SingleOrDefaultAsync(cancellationToken);

        if (student is null)
        {
            return null;
        }

        var classes = await (
                from e in dbContext.Enrollments.AsNoTracking()
                join sub in dbContext.Subjects on e.SubjectId equals sub.Id
                join prof in dbContext.Professors on sub.ProfessorId equals prof.Id
                where e.StudentId == studentId
                orderby sub.Code
                select new { sub.Id, sub.Code, sub.Name, prof.FirstName, prof.LastName })
            .ToListAsync(cancellationToken);

        // Solo se proyecta el nombre de los compañeros (regla 9): ningún otro dato sale de la base de datos.
        var classmates = await (
                from e in dbContext.Enrollments.AsNoTracking()
                join s in dbContext.Students on e.StudentId equals s.Id
                where e.StudentId != studentId
                      && dbContext.Enrollments.Any(mine => mine.StudentId == studentId && mine.SubjectId == e.SubjectId)
                orderby s.FirstName, s.LastName
                select new { e.SubjectId, s.FirstName, s.LastName })
            .ToListAsync(cancellationToken);

        var classmatesBySubject = classmates.ToLookup(x => x.SubjectId, x => $"{x.FirstName} {x.LastName}");

        return new StudentClassmatesDto(
            student.Id,
            $"{student.FirstName} {student.LastName}",
            classes
                .Select(c => new ClassmatesBySubjectDto(
                    c.Id,
                    c.Code,
                    c.Name,
                    $"{c.FirstName} {c.LastName}",
                    classmatesBySubject[c.Id].ToList()))
                .ToList());
    }
}