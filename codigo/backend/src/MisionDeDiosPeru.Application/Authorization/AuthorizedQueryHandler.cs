using MisionDeDiosPeru.Application.Abstractions.Messaging;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Application.Authorization;

/// <summary>Igual que <see cref="AuthorizedCommandHandler{TCommand, TResponse}"/>, para consultas.</summary>
internal sealed class AuthorizedQueryHandler<TQuery, TResponse>(
    IQueryHandler<TQuery, TResponse> inner,
    ICurrentUser currentUser) : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        var error = RequestAuthorization<TQuery>.Check(currentUser);

        return error is null
            ? inner.HandleAsync(query, cancellationToken)
            : Task.FromResult(Result<TResponse>.Failure(error));
    }
}
