using Microsoft.AspNetCore.Mvc;
using Nexus.Api.Contracts;
using Nexus.Application.Enrollments;
using Nexus.Application.Ports.In;
using Nexus.Application.Students;

namespace Nexus.Api.Controllers;

/// <summary>Inscripción de materias del estudiante.</summary>
[ApiController]
[Route("api/students/{id:int}/subjects")]
[Produces("application/json")]
[Tags("Inscripción de materias")]
public sealed class StudentSubjectsController : ControllerBase
{
    /// <summary>Reemplaza la selección completa de materias del estudiante.</summary>
    /// <remarks>Máximo 3 materias (9 créditos) y ninguna pareja de materias del mismo profesor.</remarks>
    /// <response code="200">Selección guardada.</response>
    /// <response code="400">Datos inválidos o materias inexistentes.</response>
    /// <response code="404">El estudiante no existe.</response>
    /// <response code="422">La selección viola una regla de negocio.</response>
    [HttpPut]
    [ProducesResponseType<StudentDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public Task<StudentDetailsDto> Select(
        int id,
        SelectSubjectsRequest request,
        [FromServices] ISelectSubjectsUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(new SelectSubjectsCommand(id, request.SubjectIds), cancellationToken);

    /// <summary>Inscribe una materia adicional.</summary>
    /// <response code="200">Materia inscrita.</response>
    /// <response code="404">El estudiante o la materia no existen.</response>
    /// <response code="422">La inscripción viola una regla de negocio.</response>
    [HttpPost("{subjectId:int}")]
    [ProducesResponseType<StudentDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public Task<StudentDetailsDto> Enroll(
        int id,
        int subjectId,
        [FromServices] IEnrollInSubjectUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(id, subjectId, cancellationToken);

    /// <summary>Retira una materia inscrita.</summary>
    /// <response code="200">Materia retirada.</response>
    /// <response code="404">El estudiante no existe o no está inscrito en la materia.</response>
    [HttpDelete("{subjectId:int}")]
    [ProducesResponseType<StudentDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<StudentDetailsDto> Drop(
        int id,
        int subjectId,
        [FromServices] IDropSubjectUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(id, subjectId, cancellationToken);
}