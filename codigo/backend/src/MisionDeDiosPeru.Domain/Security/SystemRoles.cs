namespace MisionDeDiosPeru.Domain.Security;

/// <summary>
/// Roles del sistema y sus permisos por defecto (ADR 0003, opción A: un solo rol).
/// Se crean por migración (F6.1) y no se pueden borrar desde el panel.
/// Agregar un rol en el futuro = una constante aquí + filas en role_permission;
/// endpoints y handlers no cambian, porque autorizan por permiso.
/// </summary>
public static class SystemRoles
{
    public const string Administrador = "administrador";

    public static IReadOnlyDictionary<string, IReadOnlyList<string>> DefaultPermissions { get; } =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            [Administrador] = Permissions.All,
        };
}
