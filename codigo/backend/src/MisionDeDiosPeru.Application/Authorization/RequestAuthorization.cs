using System.Reflection;
using MisionDeDiosPeru.Application.Abstractions.Security;
using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Application.Authorization;

/// <summary>
/// Regla de autorización de un tipo de comando o consulta.
/// Los atributos se leen UNA sola vez por tipo (campos estáticos de una clase genérica):
/// cero reflexión por petición.
/// </summary>
internal static class RequestAuthorization<TRequest>
{
    private static readonly bool IsPublic =
        typeof(TRequest).IsDefined(typeof(PublicRequestAttribute), inherit: false);

    private static readonly string? RequiredPermission =
        typeof(TRequest).GetCustomAttribute<RequiresPermissionAttribute>(inherit: false)?.Permission;

    // Declarado DESPUÉS de los dos anteriores: los campos estáticos se inicializan en orden textual.
    private static readonly bool IsAmbiguous = IsPublic && RequiredPermission is not null;

    /// <returns><c>null</c> si está autorizado; si no, el error que corresponde.</returns>
    public static Error? Check(ICurrentUser user)
    {
        // Fallo cerrado: [PublicRequest] + [RequiresPermission] a la vez es un error de diseño;
        // nunca se resuelve a favor de "público".
        if (IsAmbiguous)
        {
            return AuthorizationErrors.AmbiguousPolicy;
        }

        if (IsPublic)
        {
            return null;
        }

        // Fallo cerrado: un caso de uso sin permiso declarado nunca se ejecuta.
        if (RequiredPermission is null)
        {
            return AuthorizationErrors.PolicyMissing;
        }

        if (!user.IsAuthenticated)
        {
            return AuthorizationErrors.NotAuthenticated;
        }

        return user.HasPermission(RequiredPermission) ? null : AuthorizationErrors.MissingPermission;
    }
}
