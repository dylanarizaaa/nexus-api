using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nexus.Application.Ports.Out;
using Nexus.Infrastructure.Persistence;
using Nexus.Infrastructure.Persistence.ReadModels;
using Nexus.Infrastructure.Persistence.Repositories;

namespace Nexus.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registra los adaptadores secundarios: persistencia (EF Core) y health checks.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.Configure<PersistenceOptions>(configuration.GetSection(PersistenceOptions.SectionName));

        services.AddDbContext<NexusDbContext>((serviceProvider, options) =>
        {
            var persistence = serviceProvider.GetRequiredService<IOptions<PersistenceOptions>>().Value;
            var connectionString = serviceProvider.GetRequiredService<IConfiguration>().GetConnectionString(PersistenceOptions.ConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Falta la cadena de conexión 'ConnectionStrings:{PersistenceOptions.ConnectionStringName}'.");
            }

            switch (persistence.Provider)
            {
                case DatabaseProvider.SqlServer:
                    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
                    break;
                case DatabaseProvider.MySql:
                    options.UseMySQL(connectionString);
                    break;
                case DatabaseProvider.Sqlite:
                    options.UseSqlite(connectionString);
                    break;
                default:
                    throw new InvalidOperationException($"Proveedor de base de datos no soportado: {persistence.Provider}.");
            }
        });

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<ICreditProgramRepository, CreditProgramRepository>();
        services.AddScoped<IStudentReadRepository, StudentReadRepository>();
        services.AddScoped<ICatalogReadRepository, CatalogReadRepository>();

        services.AddHealthChecks().AddDbContextCheck<NexusDbContext>("database");

        return services;
    }

    /// <summary>
    /// Crea el esquema y los datos de referencia si <see cref="PersistenceOptions.EnsureCreated"/> está activo.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<PersistenceOptions>>().Value;

        if (options.EnsureCreated)
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<NexusDbContext>();
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        }
    }
}