using Microsoft.OpenApi;
using Nexus.Api.ErrorHandling;

namespace Nexus.Api;

internal static class PresentationServiceCollectionExtensions
{
    public const string CorsPolicyName = "frontend";

    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddControllers(options =>
                // La validación de la entrada la hacen los validadores de la capa de aplicación.
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

        services.AddProblemDetails();
        services.AddExceptionHandler<ApiExceptionHandler>();

        services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info = new OpenApiInfo
            {
                Title = "Nexus API · Registro de estudiantes",
                Version = "v1",
                Description =
                    "API para el registro en línea de estudiantes en un programa de créditos. " +
                    "Reglas: 10 materias de 3 créditos, 5 profesores con 2 materias cada uno, " +
                    "máximo 3 materias por estudiante y sin repetir profesor.",
            };
            return Task.CompletedTask;
        }));

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options => options.AddPolicy(CorsPolicyName, policy =>
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

        return services;
    }
}