using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Domain.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Application.UnitTests.Authorization;

// Comandos de prueba: uno con permiso, uno público y uno SIN declaración.
[RequiresPermission(Permissions.Campaigns.Publish)]
public sealed record ComandoQueExigePublicar : ICommand<string>;

[PublicRequest]
public sealed record ComandoPublico : ICommand<string>;

public sealed record ComandoSinPermisoDeclarado : ICommand<string>;

[PublicRequest]
[RequiresPermission(Permissions.Campaigns.Publish)]
public sealed record ComandoAmbiguo : ICommand<string>;

/// <summary>
/// Testigo compartido: el handler concreto ya no se puede resolver del contenedor
/// (solo existe dentro del decorador), así que avisa por aquí si llegó a ejecutarse.
/// </summary>
public sealed class RegistroDeEjecucion
{
    public bool FueEjecutado { get; set; }
}

public sealed class HandlerDePrueba<TCommand>(RegistroDeEjecucion registro) : ICommandHandler<TCommand, string>
    where TCommand : ICommand<string>
{
    public Task<Result<string>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        registro.FueEjecutado = true;
        return Task.FromResult(Result<string>.Success("ejecutado"));
    }
}

public sealed class UsuarioDePrueba(bool autenticado, params string[] permisos) : ICurrentUser
{
    public bool IsAuthenticated => autenticado;

    public Guid? UserId => autenticado ? Guid.Empty : null;

    public bool HasPermission(string permission) => autenticado && permisos.Contains(permission);
}
