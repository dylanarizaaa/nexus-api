namespace Nexus.Infrastructure.Persistence;

public enum DatabaseProvider
{
    SqlServer,
    MySql,
    Sqlite,
}

/// <summary>Configuración de la sección <c>Persistence</c> de appsettings.</summary>
public sealed class PersistenceOptions
{
    public const string SectionName = "Persistence";
    public const string ConnectionStringName = "Nexus";

    /// <summary>Motor de base de datos del adaptador de persistencia.</summary>
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.SqlServer;

    /// <summary>
    /// Si es <c>true</c>, crea el esquema y los datos de referencia al iniciar cuando la base no existe
    /// (útil para desarrollo y pruebas). En otros entornos el esquema se crea con los scripts de <c>database/</c>.
    /// </summary>
    public bool EnsureCreated { get; set; }
}