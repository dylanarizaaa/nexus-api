using Nexus.Application.Common;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;

namespace Nexus.Application.Students;

public sealed class DeleteStudentUseCase(IStudentRepository students, IUnitOfWork unitOfWork) : IDeleteStudentUseCase
{
    public async Task ExecuteAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var student = await students.GetRequiredAsync(studentId, cancellationToken);
        students.Remove(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}