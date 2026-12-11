using Nexus.Application.Common;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;

namespace Nexus.Application.Students;

public sealed class GetStudentUseCase(IStudentReadRepository reads) : IGetStudentUseCase
{
    public Task<StudentDetailsDto> ExecuteAsync(int studentId, CancellationToken cancellationToken = default) =>
        reads.GetRequiredDetailsAsync(studentId, cancellationToken);
}