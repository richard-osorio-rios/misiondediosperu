using System.Reflection;
using MisionDeDiosPeru.Domain.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.ArchitectureTests;

/// <summary>
/// Regla de dependencia de la Clean Architecture, verificada en cada build del CI:
/// Api → Infrastructure → Application → Domain → Shared. Nunca al revés.
/// Sin librerías extra: se inspeccionan las referencias reales de cada ensamblado.
/// </summary>
public class DependencyRuleTests
{
    private const string Prefijo = "MisionDeDiosPeru.";

    private static readonly Assembly Shared = typeof(Result).Assembly;
    private static readonly Assembly Domain = typeof(Permissions).Assembly;
    private static readonly Assembly Application = typeof(MisionDeDiosPeru.Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(MisionDeDiosPeru.Infrastructure.DependencyInjection).Assembly;

    private static string[] ProyectosReferenciados(Assembly assembly) =>
    [
        .. assembly.GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .Where(n => n.StartsWith(Prefijo, StringComparison.Ordinal)),
    ];

    private static string[] Referencias(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty)];

    [Fact]
    public void Shared_no_depende_de_ningun_proyecto()
    {
        Assert.Empty(ProyectosReferenciados(Shared));
    }

    [Fact]
    public void Domain_solo_puede_depender_de_Shared_y_no_de_frameworks()
    {
        Assert.All(ProyectosReferenciados(Domain), p => Assert.Equal("MisionDeDiosPeru.Shared", p));

        var referencias = Referencias(Domain);
        Assert.DoesNotContain(referencias, r => r.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        Assert.DoesNotContain(referencias, r => r.StartsWith("Microsoft.Extensions", StringComparison.Ordinal));
        Assert.DoesNotContain(referencias, r => r.StartsWith("Npgsql", StringComparison.Ordinal));
    }

    [Fact]
    public void Application_no_depende_de_Infrastructure_ni_de_Api()
    {
        var proyectos = ProyectosReferenciados(Application);
        Assert.DoesNotContain("MisionDeDiosPeru.Infrastructure", proyectos);
        Assert.DoesNotContain("MisionDeDiosPeru.Api", proyectos);

        var referencias = Referencias(Application);
        Assert.DoesNotContain(referencias, r => r.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        Assert.DoesNotContain(referencias, r => r.StartsWith("Npgsql", StringComparison.Ordinal));
    }

    [Fact]
    public void Infrastructure_no_depende_de_Api()
    {
        Assert.DoesNotContain("MisionDeDiosPeru.Api", ProyectosReferenciados(Infrastructure));
    }
}
