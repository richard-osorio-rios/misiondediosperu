namespace MisionDeDiosPeru.Api.Endpoints.Health;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        // "¿El proceso está vivo?": no depende de la BD ni de servicios externos.
        // /health/ready (con la BD) se agrega en F1.16.
        app.MapHealthChecks("/health/live");

        return app;
    }
}
