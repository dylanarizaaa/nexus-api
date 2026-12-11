using Nexus.Application.Common.Exceptions;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;

namespace Nexus.Application.Students;

public sealed class GetClassmatesUseCase(IStudentReadRepository reads) : IGetClassmatesUseCase
{
    public async Task<StudentClassmatesDto> ExecuteAsync(int studentId, CancellationToken cancellationToken = default) =>
        await reads.GetClassmatesAsync(studentId, cancellationToken) ?? throw NotFoundException.Student(studentId);
}