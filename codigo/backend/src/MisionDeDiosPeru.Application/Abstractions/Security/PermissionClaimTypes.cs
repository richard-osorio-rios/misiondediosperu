namespace MisionDeDiosPeru.Application.Abstractions.Security;

/// <summary>Nombres de claims propios del sistema.</summary>
public static class PermissionClaimTypes
{
    /// <summary>Un claim "perm" por cada permiso del usuario (se emiten al iniciar sesión, F6).</summary>
    public const string Permission = "perm";
}
