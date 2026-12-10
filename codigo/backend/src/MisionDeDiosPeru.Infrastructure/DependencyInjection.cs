using Microsoft.Extensions.DependencyInjection;

namespace MisionDeDiosPeru.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registra las implementaciones de infraestructura. Fases siguientes agregan aquí:
    /// NpgsqlDataSource (F1.9), stores de Identity (F6), R2 (F7), Resend y Turnstile (F8).
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Reloj inyectable: las reglas con fechas (retención, expiración) se prueban
        // con un TimeProvider falso, nunca con DateTime.UtcNow directo.
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
