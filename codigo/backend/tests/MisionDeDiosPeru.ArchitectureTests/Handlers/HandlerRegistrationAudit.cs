using Microsoft.Extensions.DependencyInjection;
using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Authorization;

namespace MisionDeDiosPeru.ArchitectureTests.Handlers;

/// <summary>
/// Revisa un contenedor DI y devuelve cada forma de ejecutar un handler SIN pasar por
/// la autorización. Se usa contra el contenedor real y contra contenedores "trampa"
/// (para demostrar que la auditoría sí detecta las violaciones).
/// </summary>
internal static class HandlerRegistrationAudit
{
    private static readonly Type[] HandlerInterfaces = [typeof(ICommandHandler<,>), typeof(IQueryHandler<,>)];

    private static readonly Type[] AuthorizationDecorators =
        [typeof(AuthorizedCommandHandler<,>), typeof(AuthorizedQueryHandler<,>)];

    public static bool IsHandlerInterface(Type type) =>
        type.IsGenericType && HandlerInterfaces.Contains(type.GetGenericTypeDefinition());

    public static bool IsAuthorizationDecorator(Type type) =>
        type.IsGenericType && AuthorizationDecorators.Contains(type.GetGenericTypeDefinition());

    /// <summary>Clase concreta que implementa un handler y no es un decorador de autorización.</summary>
    public static bool IsConcreteHandler(Type type) =>
        type is { IsClass: true, IsAbstract: false }
        && !IsAuthorizationDecorator(type)
        && type.GetInterfaces().Any(IsHandlerInterface);

    public static IReadOnlyList<string> FindViolations(IServiceCollection services)
    {
        var violations = new List<string>();

        // 1. Un handler concreto registrado como servicio propio se podría resolver
        //    directamente, sin el decorador.
        foreach (var descriptor in services)
        {
            if (IsConcreteHandler(descriptor.ServiceType))
            {
                violations.Add($"{descriptor.ServiceType.FullName} está registrado como servicio: se puede resolver sin autorización.");
            }
        }

        // 2. Cada interfaz de handler registrada debe resolverse SIEMPRE como un decorador.
        // ValidateScopes: un handler scoped resuelto desde la raíz o un singleton que capture
        // ICurrentUser (scoped) falla aquí y no en producción.
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();

        var handlerServiceTypes = services
            .Select(d => d.ServiceType)
            .Where(IsHandlerInterface)
            .Distinct();

        foreach (var serviceType in handlerServiceTypes)
        {
            foreach (var instance in scope.ServiceProvider.GetServices(serviceType))
            {
                if (instance is null || !IsAuthorizationDecorator(instance.GetType()))
                {
                    violations.Add($"{serviceType} se resuelve como {instance?.GetType().FullName ?? "null"}, sin AuthorizedCommandHandler/AuthorizedQueryHandler.");
                }
            }
        }

        return violations;
    }
}
