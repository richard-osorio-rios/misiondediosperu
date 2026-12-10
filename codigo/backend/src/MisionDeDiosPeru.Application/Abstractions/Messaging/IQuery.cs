namespace MisionDeDiosPeru.Application.Abstractions.Messaging;

/// <summary>
/// Caso de uso de solo lectura (CQRS, sin MediatR).
/// Cada consulta tiene exactamente un <see cref="IQueryHandler{TQuery, TResponse}"/>.
/// </summary>
public interface IQuery<TResponse>
{
}
