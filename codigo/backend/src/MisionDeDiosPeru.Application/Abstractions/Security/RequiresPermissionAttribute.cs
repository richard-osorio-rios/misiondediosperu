namespace MisionDeDiosPeru.Application.Abstractions.Security;

/// <summary>
/// Declara el permiso que exige un comando o consulta. Sin este atributo (ni
/// <see cref="PublicRequestAttribute"/>) el caso de uso se RECHAZA: deny-by-default.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class RequiresPermissionAttribute(string permission) : Attribute
{
    public string Permission { get; } = permission;
}
