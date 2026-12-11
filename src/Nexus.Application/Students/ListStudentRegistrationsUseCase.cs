using FluentValidation;
using Nexus.Application.Common.Pagination;
using Nexus.Application.Common.Validation;
using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;

namespace Nexus.Application.Students;

public sealed class ListStudentRegistrationsUseCase(
    IValidator<ListStudentRegistrationsQuery> validator,
    IStudentReadRepository reads) : IListStudentRegistrationsUseCase
{
    public async Task<PagedResult<StudentRegistrationDto>> ExecuteAsync(
        ListStudentRegistrationsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        await validator.EnsureValidAsync(query, cancellationToken);

        return await reads.ListRegistrationsAsync(query with { Search = query.Search?.Trim() }, cancellationToken);
    }
}