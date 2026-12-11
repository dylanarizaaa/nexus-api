using Microsoft.AspNetCore.Mvc;
using Nexus.Application.Catalog;
using Nexus.Application.Ports.In;

namespace Nexus.Api.Controllers;

/// <summary>Catálogo académico: programas de créditos, materias y profesores.</summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("Catálogo académico")]
public sealed class CatalogController : ControllerBase
{
    /// <summary>Programas de créditos disponibles y sus reglas de inscripción.</summary>
    [HttpGet("programs")]
    [ProducesResponseType<IReadOnlyList<CreditProgramDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<CreditProgramDto>> ListPrograms(
        [FromServices] IListCreditProgramsUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(cancellationToken);

    /// <summary>Las 10 materias del programa (3 créditos cada una) con su profesor.</summary>
    [HttpGet("subjects")]
    [ProducesResponseType<IReadOnlyList<SubjectDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<SubjectDto>> ListSubjects(
        [FromServices] IListSubjectsUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(cancellationToken);

    /// <summary>Los 5 profesores con las 2 materias que dicta cada uno.</summary>
    [HttpGet("professors")]
    [ProducesResponseType<IReadOnlyList<ProfessorDto>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<ProfessorDto>> ListProfessors(
        [FromServices] IListProfessorsUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(cancellationToken);
}