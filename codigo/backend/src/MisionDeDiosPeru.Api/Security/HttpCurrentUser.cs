using System.Security.Claims;
using MisionDeDiosPeru.Application.Abstractions.Security;

namespace MisionDeDiosPeru.Api.Security;

/// <summary>Implementación de <see cref="ICurrentUser"/> basada en los claims de la petición.</summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId =>
        Guid.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public bool HasPermission(string permission) =>
        IsAuthenticated && Principal!.HasClaim(PermissionClaimTypes.Permission, permission);
}
