using Nexus.Api;
using Nexus.Application;
using Nexus.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Raíz de composición: aquí se conectan los puertos del núcleo con sus adaptadores.
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration);

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Configuration.GetValue<bool>("OpenApi:Enabled"))
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Nexus API v1");
        options.DocumentTitle = "Nexus API";
    });
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseCors(PresentationServiceCollectionExtensions.CorsPolicyName);

app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();

/// <summary>Punto de entrada; parcial para poder usarlo desde las pruebas de integración.</summary>
public partial class Program;