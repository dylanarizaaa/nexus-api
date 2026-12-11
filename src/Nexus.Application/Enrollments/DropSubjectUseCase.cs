using Nexus.Application.Common;
using Nexus.Application.Common.Exceptions;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;

namespace Nexus.Application.Enrollments;

public sealed class DropSubjectUseCase(
    IStudentRepository students,
    IStudentReadRepository reads,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IDropSubjectUseCase
{
    public async Task<StudentDetailsDto> ExecuteAsync(int studentId, int subjectId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetRequiredAsync(studentId, cancellationToken);

        if (!student.IsEnrolledIn(subjectId))
        {
            throw NotFoundException.Enrollment(studentId, subjectId);
        }

        student.Unenroll(subjectId, timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await reads.GetRequiredDetailsAsync(student.Id, cancellationToken);
    }
}