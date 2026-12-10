using Microsoft.Extensions.DependencyInjection;
using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Application.Authorization;
using MisionDeDiosPeru.Domain.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Application.UnitTests.Authorization;

public class RequestAuthorizationTests
{
    private static async Task<(Result<string> Resultado, bool Ejecutado)> Ejecutar<TCommand>(
        TCommand comando, ICurrentUser usuario)
        where TCommand : ICommand<string>
    {
        var registro = new RegistroDeEjecucion();

        var services = new ServiceCollection();
        services.AddSingleton(usuario);
        services.AddSingleton(registro);
        services.AddCommandHandler<TCommand, string, HandlerDePrueba<TCommand>>();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<TCommand, string>>();
        var resultado = await handler.HandleAsync(comando, CancellationToken.None);

        return (resultado, registro.FueEjecutado);
    }

    [Fact]
    public async Task Con_el_permiso_requerido_el_handler_se_ejecuta()
    {
        var usuario = new UsuarioDePrueba(autenticado: true, Permissions.Campaigns.Publish);

        var (resultado, ejecutado) = await Ejecutar(new ComandoQueExigePublicar(), usuario);

        Assert.True(resultado.IsSuccess);
        Assert.True(ejecutado);
    }

    [Fact]
    public async Task Sin_el_permiso_se_rechaza_con_Forbidden_y_el_handler_no_se_ejecuta()
    {
        var usuarioSinPublicar = new UsuarioDePrueba(autenticado: true, Permissions.Campaigns.Write);

        var (resultado, ejecutado) = await Ejecutar(new ComandoQueExigePublicar(), usuarioSinPublicar);

        Assert.Equal(AuthorizationErrors.MissingPermission, resultado.Error);
        Assert.False(ejecutado);
    }

    [Fact]
    public async Task Sin_sesion_se_rechaza_con_Unauthorized()
    {
        var anonimo = new UsuarioDePrueba(autenticado: false);

        var (resultado, ejecutado) = await Ejecutar(new ComandoQueExigePublicar(), anonimo);

        Assert.Equal(AuthorizationErrors.NotAuthenticated, resultado.Error);
        Assert.False(ejecutado);
    }

    [Fact]
    public async Task Un_comando_sin_permiso_declarado_se_rechaza_aunque_el_usuario_tenga_todos_los_permisos()
    {
        var administrador = new UsuarioDePrueba(autenticado: true, [.. Permissions.All]);

        var (resultado, ejecutado) = await Ejecutar(new ComandoSinPermisoDeclarado(), administrador);

        Assert.Equal(AuthorizationErrors.PolicyMissing, resultado.Error);
        Assert.False(ejecutado);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Un_comando_publico_y_con_permiso_a_la_vez_se_rechaza_siempre(bool autenticado)
    {
        var usuario = autenticado
            ? new UsuarioDePrueba(autenticado: true, [.. Permissions.All])
            : new UsuarioDePrueba(autenticado: false);

        var (resultado, ejecutado) = await Ejecutar(new ComandoAmbiguo(), usuario);

        Assert.Equal(AuthorizationErrors.AmbiguousPolicy, resultado.Error);
        Assert.False(ejecutado);
    }

    [Fact]
    public async Task Un_comando_publico_se_ejecuta_sin_sesion()
    {
        var anonimo = new UsuarioDePrueba(autenticado: false);

        var (resultado, ejecutado) = await Ejecutar(new ComandoPublico(), anonimo);

        Assert.True(resultado.IsSuccess);
        Assert.True(ejecutado);
    }
}
