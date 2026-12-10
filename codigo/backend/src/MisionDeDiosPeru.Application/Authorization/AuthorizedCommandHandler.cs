using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Application.Authorization;

/// <summary>
/// Decorador que envuelve a CADA handler de comando: el handler real solo se ejecuta
/// si el usuario tiene el permiso declarado. La autorización no depende de que el
/// endpoint "se acuerde" de comprobarla (OWASP A01).
/// </summary>
internal sealed class AuthorizedCommandHandler<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> inner,
    ICurrentUser currentUser) : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var error = RequestAuthorization<TCommand>.Check(currentUser);

        return error is null
            ? inner.HandleAsync(command, cancellationToken)
            : Task.FromResult(Result<TResponse>.Failure(error));
    }
}
