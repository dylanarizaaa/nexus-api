using Nexus.Application.Catalog;

namespace Nexus.Application.Ports.In;

/// <summary>Regla 3 y 4: las 10 materias, de 3 créditos cada una.</summary>
public interface IListSubjectsUseCase
{
    Task<IReadOnlyList<SubjectDto>> ExecuteAsync(CancellationToken cancellationToken = default);
}

/// <summary>Regla 6: los 5 profesores con las 2 materias que dicta cada uno.</summary>
public interface IListProfessorsUseCase
{
    Task<IReadOnlyList<ProfessorDto>> ExecuteAsync(CancellationToken cancellationToken = default);
}

/// <summary>Regla 2: programas de créditos a los que se puede adherir el estudiante.</summary>
public interface IListCreditProgramsUseCase
{
    Task<IReadOnlyList<CreditProgramDto>> ExecuteAsync(CancellationToken cancellationToken = default);
}