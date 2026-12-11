using Nexus.Application.Ports.In;
using Nexus.Application.Ports.Out;

namespace Nexus.Application.Catalog;

public sealed class ListSubjectsUseCase(ICatalogReadRepository catalog) : IListSubjectsUseCase
{
    public Task<IReadOnlyList<SubjectDto>> ExecuteAsync(CancellationToken cancellationToken = default) =>
        catalog.ListSubjectsAsync(cancellationToken);
}

public sealed class ListProfessorsUseCase(ICatalogReadRepository catalog) : IListProfessorsUseCase
{
    public Task<IReadOnlyList<ProfessorDto>> ExecuteAsync(CancellationToken cancellationToken = default) =>
        catalog.ListProfessorsAsync(cancellationToken);
}

public sealed class ListCreditProgramsUseCase(ICatalogReadRepository catalog) : IListCreditProgramsUseCase
{
    public Task<IReadOnlyList<CreditProgramDto>> ExecuteAsync(CancellationToken cancellationToken = default) =>
        catalog.ListCreditProgramsAsync(cancellationToken);
}