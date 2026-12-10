namespace MisionDeDiosPeru.Application.Abstractions.Security;

/// <summary>
/// Puerto: quién ejecuta el caso de uso. La implementación vive en la capa de
/// presentación (lee los claims del token); Application no conoce HTTP.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    Guid? UserId { get; }

    bool HasPermission(string permission);
}
