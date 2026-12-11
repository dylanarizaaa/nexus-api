using System.Reflection;
using Nexus.Application.Ports.In;
using Nexus.Domain.Students;
using Nexus.Infrastructure.Persistence;

namespace Nexus.Architecture.Tests;

/// <summary>
/// Verifica la regla de dependencias de la arquitectura hexagonal:
/// las dependencias apuntan siempre hacia el núcleo (Api → Application → Domain; Infrastructure → Application).
/// </summary>
public sealed class HexagonalDependencyTests
{
    private static readonly Assembly Domain = typeof(Student).Assembly;
    private static readonly Assembly Application = typeof(IRegisterStudentUseCase).Assembly;
    private static readonly Assembly Infrastructure = typeof(NexusDbContext).Assembly;
    private static readonly Assembly Api = typeof(Program).Assembly;

    private static string[] References(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!).ToArray();

    [Fact]
    public void Domain_does_not_depend_on_any_other_layer_or_framework()
    {
        var references = References(Domain);

        references.ShouldNotContain(name => name.StartsWith("Nexus.", StringComparison.Ordinal));
        references.ShouldNotContain(name => name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
        references.ShouldNotContain(name => name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        references.ShouldNotContain(name => name.StartsWith("FluentValidation", StringComparison.Ordinal));
    }

    [Fact]
    public void Application_depends_only_on_the_domain()
    {
        var references = References(Application);

        references.ShouldContain(Domain.GetName().Name!);
        references.ShouldNotContain(Infrastructure.GetName().Name!);
        references.ShouldNotContain(Api.GetName().Name!);
        references.ShouldNotContain(name => name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
        references.ShouldNotContain(name => name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_the_api()
    {
        References(Infrastructure).ShouldNotContain(Api.GetName().Name!);
    }

    [Fact]
    public void Driven_adapters_are_internal_and_only_reachable_through_ports()
    {
        var publicAdapters = Infrastructure.GetExportedTypes()
            .Where(t => t.Namespace is not null
                        && (t.Namespace.EndsWith(".Repositories", StringComparison.Ordinal)
                            || t.Namespace.EndsWith(".ReadModels", StringComparison.Ordinal)))
            .Select(t => t.FullName)
            .ToList();

        publicAdapters.ShouldBeEmpty();
    }

    [Fact]
    public void Every_driving_port_has_exactly_one_use_case_implementation()
    {
        var ports = Application.GetTypes()
            .Where(t => t.IsInterface && t.Namespace == typeof(IRegisterStudentUseCase).Namespace)
            .ToList();

        ports.Count.ShouldBeGreaterThan(0);

        foreach (var port in ports)
        {
            Application.GetTypes()
                .Count(t => t is { IsClass: true, IsAbstract: false } && port.IsAssignableFrom(t))
                .ShouldBe(1, $"{port.Name} debe tener una única implementación");
        }
    }

    [Fact]
    public void Domain_entities_do_not_expose_public_setters()
    {
        var publicSetters = Domain.GetExportedTypes()
            .Where(t => t.IsClass)
            .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Where(p => p.DeclaringType!.Assembly == Domain && p.SetMethod?.IsPublic == true)
            .Select(p => $"{p.DeclaringType!.Name}.{p.Name}")
            .ToList();

        publicSetters.ShouldBeEmpty();
    }
}