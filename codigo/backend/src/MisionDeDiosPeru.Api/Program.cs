using MisionDeDiosPeru.Api;
using MisionDeDiosPeru.Api.Endpoints.Health;

var builder = WebApplication.CreateBuilder(args);

// OWASP A02: no anunciar el servidor (cabecera "Server: Kestrel").
builder.WebHost.ConfigureKestrel(kestrel => kestrel.AddServerHeader = false);

// Raíz de composición única (la misma que verifican las ArchitectureTests).
builder.Services.AddMisionDeDiosPeru();

var app = builder.Build();

// Pipeline. El orden completo (auth, rate limit, etc.) se completa en F1.11–F1.15.
app.UseExceptionHandler();   // OWASP A10: ProblemDetails, nunca stack traces
app.UseStatusCodePages();

app.MapHealthEndpoints();

app.Run();
