using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nexus.Application.Common.Exceptions;
using Nexus.Domain.Common;

namespace Nexus.Api.ErrorHandling;

/// <summary>
/// Traduce las excepciones del núcleo (dominio y aplicación) a respuestas HTTP con formato
/// Problem Details (RFC 9457). Las excepciones no controladas se dejan al manejador por defecto (500).
/// </summary>
internal sealed partial class ApiExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problem = exception switch
        {
            ValidationFailedException validation => new HttpValidationProblemDetails(ToCamelCase(validation.Errors))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos de entrada inválidos.",
                Detail = validation.Message,
            },
            NotFoundException notFound => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado.",
                Detail = notFound.Message,
            },
            ConflictException conflict => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflicto con el estado actual de los datos.",
                Detail = conflict.Message,
            },
            DomainException domain => new ProblemDetails
            {
                Status = StatusCodes.Status422UnprocessableEntity,
                Title = "La operación viola una regla de negocio.",
                Detail = domain.Message,
                Extensions = { ["code"] = domain.Code },
            },
            _ => null,
        };

        if (problem is null)
        {
            return false;
        }

        LogHandledException(logger, problem.Status!.Value, exception.GetType().Name, exception.Message);

        httpContext.Response.StatusCode = problem.Status.Value;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    private static Dictionary<string, string[]> ToCamelCase(IReadOnlyDictionary<string, string[]> errors) =>
        errors.ToDictionary(pair => JsonNamingPolicy.CamelCase.ConvertName(pair.Key), pair => pair.Value);

    [LoggerMessage(Level = LogLevel.Information, Message = "Solicitud rechazada con {StatusCode} ({ExceptionType}): {Reason}")]
    private static partial void LogHandledException(ILogger logger, int statusCode, string exceptionType, string reason);
}