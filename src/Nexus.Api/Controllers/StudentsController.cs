using Microsoft.AspNetCore.Mvc;
using Nexus.Api.Contracts;
using Nexus.Application.Common.Pagination;
using Nexus.Application.Ports.In;
using Nexus.Application.Students;

namespace Nexus.Api.Controllers;

/// <summary>CRUD del registro en línea de estudiantes y consultas entre estudiantes.</summary>
[ApiController]
[Route("api/students")]
[Produces("application/json")]
[Tags("Estudiantes")]
public sealed class StudentsController : ControllerBase
{
    /// <summary>Registra en línea a un estudiante en un programa de créditos.</summary>
    /// <remarks>Opcionalmente puede inscribir de una vez sus materias (máximo 3, sin repetir profesor).</remarks>
    /// <response code="201">Estudiante registrado.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="409">Ya existe un estudiante con el mismo correo o documento.</response>
    /// <response code="422">La selección de materias viola una regla de negocio.</response>
    [HttpPost]
    [ProducesResponseType<StudentDetailsDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<StudentDetailsDto>> Register(
        RegisterStudentRequest request,
        [FromServices] IRegisterStudentUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new RegisterStudentCommand(
            request.FirstName ?? string.Empty,
            request.LastName ?? string.Empty,
            request.DocumentNumber ?? string.Empty,
            request.Email ?? string.Empty,
            request.CreditProgramId ?? 0,
            request.SubjectIds);

        var student = await useCase.ExecuteAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    /// <summary>Lista los registros de los estudiantes (nombre, programa, materias y créditos).</summary>
    /// <remarks>
    /// Cualquier estudiante puede consultar en línea los registros de los demás. Por privacidad no se
    /// exponen correo ni documento.
    /// </remarks>
    /// <param name="search">Filtro opcional por nombre.</param>
    /// <param name="page">Página (desde 1).</param>
    /// <param name="pageSize">Tamaño de página (1 a 100).</param>
    /// <param name="useCase">Caso de uso.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    [HttpGet]
    [ProducesResponseType<PagedResult<StudentRegistrationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public Task<PagedResult<StudentRegistrationDto>> List(
        [FromQuery] string? search,
        [FromServices] IListStudentRegistrationsUseCase useCase,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        useCase.ExecuteAsync(new ListStudentRegistrationsQuery(page, pageSize, search), cancellationToken);

    /// <summary>Obtiene el detalle de un estudiante.</summary>
    /// <response code="200">Estudiante encontrado.</response>
    /// <response code="404">El estudiante no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType<StudentDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<StudentDetailsDto> GetById(
        int id,
        [FromServices] IGetStudentUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(id, cancellationToken);

    /// <summary>Actualiza los datos personales y el programa de créditos del estudiante.</summary>
    /// <response code="200">Estudiante actualizado.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="404">El estudiante no existe.</response>
    /// <response code="409">El correo o documento ya pertenece a otro estudiante.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType<StudentDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<StudentDetailsDto> Update(
        int id,
        UpdateStudentRequest request,
        [FromServices] IUpdateStudentUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(
            new UpdateStudentCommand(
                id,
                request.FirstName ?? string.Empty,
                request.LastName ?? string.Empty,
                request.DocumentNumber ?? string.Empty,
                request.Email ?? string.Empty,
                request.CreditProgramId ?? 0),
            cancellationToken);

    /// <summary>Elimina el registro del estudiante y sus inscripciones.</summary>
    /// <response code="204">Estudiante eliminado.</response>
    /// <response code="404">El estudiante no existe.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id,
        [FromServices] IDeleteStudentUseCase useCase,
        CancellationToken cancellationToken)
    {
        await useCase.ExecuteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>Nombres de los alumnos con quienes el estudiante comparte cada clase.</summary>
    /// <response code="200">Clases del estudiante con el nombre de sus compañeros.</response>
    /// <response code="404">El estudiante no existe.</response>
    [HttpGet("{id:int}/classmates")]
    [ProducesResponseType<StudentClassmatesDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<StudentClassmatesDto> GetClassmates(
        int id,
        [FromServices] IGetClassmatesUseCase useCase,
        CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(id, cancellationToken);
}