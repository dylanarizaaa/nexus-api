using FluentValidation;
using Nexus.Application.Common;
using Nexus.Application.Common.Validation;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;
using Nexus.Domain.Students;

namespace Nexus.Application.Students;

public sealed class RegisterStudentUseCase(
    IValidator<RegisterStudentCommand> validator,
    IStudentRepository students,
    ISubjectRepository subjects,
    ICreditProgramRepository programs,
    IStudentReadRepository reads,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRegisterStudentUseCase
{
    public async Task<StudentDetailsDto> ExecuteAsync(RegisterStudentCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        await validator.EnsureValidAsync(command, cancellationToken);

        var email = Email.Create(command.Email);
        await programs.EnsureExistsAsync(command.CreditProgramId, cancellationToken);
        await students.EnsureUniqueAsync(email, command.DocumentNumber, excludingStudentId: null, cancellationToken);
        var selectedSubjects = await subjects.GetExistingSubjectsAsync(command.SubjectIds ?? [], cancellationToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var student = Student.Register(command.FirstName, command.LastName, command.DocumentNumber, email, command.CreditProgramId, now);

        if (selectedSubjects.Count > 0)
        {
            student.ReplaceSubjects(selectedSubjects, now);
        }

        students.Add(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await reads.GetRequiredDetailsAsync(student.Id, cancellationToken);
    }
}