namespace MisionDeDiosPeru.Application.Abstractions.Messaging;

/// <summary>
/// Caso de uso que modifica el estado del sistema (CQRS, sin MediatR).
/// Cada comando tiene exactamente un <see cref="ICommandHandler{TCommand, TResponse}"/>.
/// </summary>
public interface ICommand<TResponse>
{
}
