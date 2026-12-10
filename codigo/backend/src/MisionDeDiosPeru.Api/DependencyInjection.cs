using MisionDeDiosPeru.Api.Security;
using MisionDeDiosPeru.Application;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Infrastructure;

namespace MisionDeDiosPeru.Api;

public static class DependencyInjection
{
    /// <summary>
    /// Raíz de composición ÚNICA de la API (Clean Architecture: de afuera hacia adentro).
    /// La usan Program.cs y las pruebas de arquitectura: así la prueba de deny-by-default
    /// revisa exactamente el mismo contenedor que corre en producción, no una copia.
    /// Todo registro nuevo va en una de las tres capas, nunca directo en Program.cs.
    /// </summary>
    public static IServiceCollection AddMisionDeDiosPeru(this IServiceCollection services) =>
        services
            .AddPresentation()
            .AddApplication()
            .AddInfrastructure();

    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddHealthChecks();

        // Adaptador del puerto ICurrentUser: lee el usuario y sus permisos del token.
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();

        return services;
    }
}
