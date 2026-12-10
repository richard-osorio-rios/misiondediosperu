using MisionDeDiosPeru.Shared.Results;

namespace MisionDeDiosPeru.Application.Authorization;

public static class AuthorizationErrors
{
    public static readonly Error PolicyMissing = Error.Forbidden(
        "auth.policy_missing",
        "La operación no declara permisos y se rechaza por defecto.");

    public static readonly Error AmbiguousPolicy = Error.Forbidden(
        "auth.policy_ambiguous",
        "La operación declara a la vez acceso público y un permiso; se rechaza por defecto.");

    public static readonly Error NotAuthenticated = Error.Unauthorized(
        "auth.not_authenticated",
        "Se requiere iniciar sesión.");

    public static readonly Error MissingPermission = Error.Forbidden(
        "auth.forbidden",
        "No tiene permiso para realizar esta operación.");
}
