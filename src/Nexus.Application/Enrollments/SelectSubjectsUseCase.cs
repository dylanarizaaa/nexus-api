using FluentValidation;
using Nexus.Application.Common;
using Nexus.Application.Common.Validation;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;
using Nexus.Application.Students;

namespace Nexus.Application.Enrollments;

public sealed class SelectSubjectsUseCase(
    IValidator<SelectSubjectsCommand> validator,
    IStudentRepository students,
    ISubjectRepository subjects,
    IStudentReadRepository reads,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ISelectSubjectsUseCase
{
    public async Task<StudentDetailsDto> ExecuteAsync(SelectSubjectsCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        await validator.EnsureValidAsync(command, cancellationToken);

        var student = await students.GetRequiredAsync(command.StudentId, cancellationToken);
        var selectedSubjects = await subjects.GetExistingSubjectsAsync(command.SubjectIds ?? [], cancellationToken);

        student.ReplaceSubjects(selectedSubjects, timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await reads.GetRequiredDetailsAsync(student.Id, cancellationToken);
    }
}