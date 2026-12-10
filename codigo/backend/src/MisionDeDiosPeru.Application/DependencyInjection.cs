using Microsoft.Extensions.DependencyInjection;
using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Application.Authorization;

namespace MisionDeDiosPeru.Application;

public static class DependencyInjection
{
    /// <summary>Registra la capa de aplicación. Cada funcionalidad agrega aquí sus handlers.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Ejemplo (F4): services.AddCommandHandler<PublishCampaignCommand, Guid, PublishCampaignHandler>();
        return services;
    }

    /// <summary>
    /// Registra un handler de comando SIEMPRE envuelto en el decorador de autorización.
    /// El handler concreto NO se registra en el contenedor: se crea dentro de la fábrica,
    /// así que no existe forma de resolverlo sin pasar por la autorización (OWASP A01).
    /// Registro explícito (sin escaneo por reflexión): rápido al arrancar y fácil de auditar.
    /// </summary>
    public static IServiceCollection AddCommandHandler<TCommand, TResponse, THandler>(this IServiceCollection services)
        where TCommand : ICommand<TResponse>
        where THandler : class, ICommandHandler<TCommand, TResponse>
    {
        services.AddScoped<ICommandHandler<TCommand, TResponse>>(sp =>
            new AuthorizedCommandHandler<TCommand, TResponse>(
                ActivatorUtilities.CreateInstance<THandler>(sp),
                sp.GetRequiredService<ICurrentUser>()));

        return services;
    }

    /// <summary>Igual que <see cref="AddCommandHandler{TCommand, TResponse, THandler}"/>, para consultas.</summary>
    public static IServiceCollection AddQueryHandler<TQuery, TResponse, THandler>(this IServiceCollection services)
        where TQuery : IQuery<TResponse>
        where THandler : class, IQueryHandler<TQuery, TResponse>
    {
        services.AddScoped<IQueryHandler<TQuery, TResponse>>(sp =>
            new AuthorizedQueryHandler<TQuery, TResponse>(
                ActivatorUtilities.CreateInstance<THandler>(sp),
                sp.GetRequiredService<ICurrentUser>()));

        return services;
    }
}
