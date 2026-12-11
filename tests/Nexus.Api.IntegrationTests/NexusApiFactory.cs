using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Nexus.Infrastructure.Persistence;

namespace Nexus.Api.IntegrationTests;

/// <summary>
/// Levanta la API completa (todos los adaptadores reales) sobre una base de datos aislada por fixture,
/// creada a partir del modelo de EF Core con los mismos datos de referencia que los scripts.
/// </summary>
/// <remarks>
/// Por defecto usa SQLite en memoria. Para ejecutar las mismas pruebas contra un motor real:
/// <code>
/// NEXUS_TESTS_PROVIDER=MySql
/// NEXUS_TESTS_CONNECTION="Server=localhost;Database={database};User=root;Password=..."
/// </code>
/// <c>{database}</c> se reemplaza por una base temporal que se elimina al terminar.
/// </remarks>
public sealed class NexusApiFactory : WebApplicationFactory<Program>
{
    private readonly string _provider;
    private readonly string _connectionString;
    private readonly SqliteConnection? _sqliteKeepAlive;

    public NexusApiFactory()
    {
        var database = $"nexus_tests_{Guid.NewGuid():N}";
        var provider = Environment.GetEnvironmentVariable("NEXUS_TESTS_PROVIDER");
        var template = Environment.GetEnvironmentVariable("NEXUS_TESTS_CONNECTION");

        if (string.IsNullOrWhiteSpace(provider) || provider.Equals(nameof(DatabaseProvider.Sqlite), StringComparison.OrdinalIgnoreCase))
        {
            _provider = nameof(DatabaseProvider.Sqlite);
            _connectionString = $"Data Source={database};Mode=Memory;Cache=Shared";

            // La base en memoria vive mientras haya al menos una conexión abierta.
            _sqliteKeepAlive = new SqliteConnection(_connectionString);
            _sqliteKeepAlive.Open();
        }
        else
        {
            if (template is null || !template.Contains("{database}", StringComparison.Ordinal))
            {
                throw new InvalidOperationException("NEXUS_TESTS_CONNECTION debe contener el marcador {database}.");
            }

            _provider = provider;
            _connectionString = template.Replace("{database}", database, StringComparison.Ordinal);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Nexus", _connectionString);
        builder.UseSetting("Persistence:Provider", _provider);
        builder.UseSetting("Persistence:EnsureCreated", "true");
        builder.UseSetting("OpenApi:Enabled", "true");
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
    }

    public override async ValueTask DisposeAsync()
    {
        if (_sqliteKeepAlive is null)
        {
            await using var scope = Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<NexusDbContext>().Database.EnsureDeletedAsync();
        }

        await base.DisposeAsync();

        if (_sqliteKeepAlive is not null)
        {
            await _sqliteKeepAlive.DisposeAsync();
        }
    }
}