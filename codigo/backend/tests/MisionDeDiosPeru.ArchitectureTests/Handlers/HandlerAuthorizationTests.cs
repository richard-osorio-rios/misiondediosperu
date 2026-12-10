using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using MisionDeDiosPeru.Api;
using MisionDeDiosPeru.Application;
using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Domain.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.ArchitectureTests.Handlers;

// Tipos "trampa" solo para demostrar que la auditoría detecta violaciones.
[RequiresPermission(Permissions.Campaigns.Read)]
public sealed record ConsultaDePrueba : IQuery<string>;

internal sealed class HandlerDePrueba : IQueryHandler<ConsultaDePrueba, string>
{
    public Task<Result<string>> HandleAsync(ConsultaDePrueba query, CancellationToken cancellationToken) =>
        Task.FromResult(Result<string>.Success("ok"));
}

/// <summary>
/// Deny-by-default robusto (OWASP A01). Segunda capa: FallbackPolicy en la API (F1.13).
/// </summary>
public class HandlerAuthorizationTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;

    /// <summary>La MISMA raíz de composición que Program.cs (no una copia).</summary>
    private static ServiceCollection RealContainer()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMisionDeDiosPeru();
        return services;
    }

    private static Type[] ConcreteHandlersInApplication() =>
        [.. ApplicationAssembly.GetTypes().Where(HandlerRegistrationAudit.IsConcreteHandler)];

    private static readonly Type[] RequestInterfaces = [typeof(ICommand<>), typeof(IQuery<>)];

    private static Type[] RequestsInApplication() =>
    [
        .. ApplicationAssembly.GetTypes().Where(t =>
            t is { IsAbstract: false, IsInterface: false }
            && t.GetInterfaces().Any(i => i.IsGenericType && RequestInterfaces.Contains(i.GetGenericTypeDefinition()))),
    ];

    [Fact]
    public void Todo_caso_de_uso_declara_exactamente_una_politica_de_acceso()
    {
        // Detecta en el CI lo que en ejecución sería PolicyMissing o AmbiguousPolicy.
        foreach (var request in RequestsInApplication())
        {
            var esPublico = request.IsDefined(typeof(PublicRequestAttribute), inherit: false);
            var exigePermiso = request.IsDefined(typeof(RequiresPermissionAttribute), inherit: false);

            Assert.True(
                esPublico ^ exigePermiso,
                $"{request.FullName} debe declarar [PublicRequest] O [RequiresPermission], exactamente uno.");
        }
    }

    [Fact]
    public void Todo_permiso_declarado_existe_en_el_catalogo()
    {
        foreach (var request in RequestsInApplication())
        {
            var permiso = request.GetCustomAttribute<RequiresPermissionAttribute>(inherit: false)?.Permission;
            if (permiso is not null)
            {
                Assert.Contains(permiso, Permissions.All);
            }
        }
    }

    [Fact]
    public void Todos_los_handlers_del_contenedor_real_estan_envueltos_por_el_decorador_de_autorizacion()
    {
        var violations = HandlerRegistrationAudit.FindViolations(RealContainer());

        Assert.Empty(violations);
    }

    [Fact]
    public void Todo_handler_concreto_de_Application_esta_registrado_en_el_contenedor_real()
    {
        var registered = RealContainer().Select(d => d.ServiceType).ToHashSet();

        foreach (var handler in ConcreteHandlersInApplication())
        {
            foreach (var contract in handler.GetInterfaces().Where(HandlerRegistrationAudit.IsHandlerInterface))
            {
                // Si falla: registra el handler con AddCommandHandler/AddQueryHandler en AddApplication().
                Assert.Contains(contract, registered);
            }
        }
    }

    [Fact]
    public void La_auditoria_detecta_un_handler_registrado_sin_decorador()
    {
        var services = new ServiceCollection();
        services.AddScoped<IQueryHandler<ConsultaDePrueba, string>, HandlerDePrueba>();

        Assert.NotEmpty(HandlerRegistrationAudit.FindViolations(services));
    }

    [Fact]
    public void La_auditoria_detecta_un_handler_concreto_resoluble_directamente()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ICurrentUser, UsuarioAnonimo>();
        services.AddQueryHandler<ConsultaDePrueba, string, HandlerDePrueba>();
        services.AddScoped<HandlerDePrueba>();

        Assert.NotEmpty(HandlerRegistrationAudit.FindViolations(services));
    }

    [Fact]
    public void La_auditoria_acepta_el_registro_correcto()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ICurrentUser, UsuarioAnonimo>();
        services.AddQueryHandler<ConsultaDePrueba, string, HandlerDePrueba>();

        Assert.Empty(HandlerRegistrationAudit.FindViolations(services));
    }

    [Fact]
    public void Los_handlers_concretos_de_Application_son_internal_para_que_Api_no_pueda_referenciarlos()
    {
        foreach (var handler in ConcreteHandlersInApplication())
        {
            Assert.False(handler.IsPublic || handler.IsNestedPublic, $"{handler.FullName} debe ser internal.");
        }
    }

    [Fact]
    public void Application_no_expone_sus_tipos_internal_a_Api()
    {
        var friends = ApplicationAssembly
            .GetCustomAttributes<InternalsVisibleToAttribute>()
            .Select(a => a.AssemblyName);

        Assert.DoesNotContain(friends, name => name.StartsWith("MisionDeDiosPeru.Api", StringComparison.Ordinal));
    }

    private sealed class UsuarioAnonimo : ICurrentUser
    {
        public bool IsAuthenticated => false;

        public Guid? UserId => null;

        public bool HasPermission(string permission) => false;
    }
}
