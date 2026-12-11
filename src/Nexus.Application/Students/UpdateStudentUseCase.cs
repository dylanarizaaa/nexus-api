using FluentValidation;
using Nexus.Application.Common;
using Nexus.Application.Common.Validation;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;
using Nexus.Domain.Students;

namespace Nexus.Application.Students;

public sealed class UpdateStudentUseCase(
    IValidator<UpdateStudentCommand> validator,
    IStudentRepository students,
    ICreditProgramRepository programs,
    IStudentReadRepository reads,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IUpdateStudentUseCase
{
    public async Task<StudentDetailsDto> ExecuteAsync(UpdateStudentCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        await validator.EnsureValidAsync(command, cancellationToken);
        var student = await students.GetRequiredAsync(command.StudentId, cancellationToken);

        var email = Email.Create(command.Email);
        await programs.EnsureExistsAsync(command.CreditProgramId, cancellationToken);
        await students.EnsureUniqueAsync(email, command.DocumentNumber, excludingStudentId: student.Id, cancellationToken);

        student.UpdateProfile(
            command.FirstName,
            command.LastName,
            command.DocumentNumber,
            email,
            command.CreditProgramId,
            timeProvider.GetUtcNow().UtcDateTime);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await reads.GetRequiredDetailsAsync(student.Id, cancellationToken);
    }
}