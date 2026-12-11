using Microsoft.EntityFrameworkCore;
using Nexus.Application.Ports.Out;
using Nexus.Domain.Students;

namespace Nexus.Infrastructure.Persistence.Repositories;

internal sealed class StudentRepository(NexusDbContext dbContext) : IStudentRepository
{
    public Task<Student?> GetByIdAsync(int studentId, CancellationToken cancellationToken = default) =>
        dbContext.Students
            .Include(s => s.Enrollments)
            .SingleOrDefaultAsync(s => s.Id == studentId, cancellationToken);

    public Task<bool> EmailExistsAsync(Email email, int? excludingStudentId = null, CancellationToken cancellationToken = default) =>
        dbContext.Students.AnyAsync(
            s => s.Email == email && (excludingStudentId == null || s.Id != excludingStudentId),
            cancellationToken);

    public Task<bool> DocumentNumberExistsAsync(string documentNumber, int? excludingStudentId = null, CancellationToken cancellationToken = default) =>
        dbContext.Students.AnyAsync(
            s => s.DocumentNumber == documentNumber && (excludingStudentId == null || s.Id != excludingStudentId),
            cancellationToken);

    public void Add(Student student) => dbContext.Students.Add(student);

    public void Remove(Student student) => dbContext.Students.Remove(student);
}