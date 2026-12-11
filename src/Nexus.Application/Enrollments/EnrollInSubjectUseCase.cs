using Nexus.Application.Common;
using Nexus.Application.Common.Exceptions;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;

namespace Nexus.Application.Enrollments;

public sealed class EnrollInSubjectUseCase(
    IStudentRepository students,
    ISubjectRepository subjects,
    IStudentReadRepository reads,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IEnrollInSubjectUseCase
{
    public async Task<StudentDetailsDto> ExecuteAsync(int studentId, int subjectId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetRequiredAsync(studentId, cancellationToken);
        var subject = await subjects.GetByIdAsync(subjectId, cancellationToken) ?? throw NotFoundException.Subject(subjectId);

        student.EnrollIn(subject, timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await reads.GetRequiredDetailsAsync(student.Id, cancellationToken);
    }
}