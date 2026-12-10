using System.Text.RegularExpressions;
using MisionDeDiosPeru.Domain.Security;

namespace MisionDeDiosPeru.Domain.UnitTests.Security;

public class PermissionsCatalogTests
{
    [Fact]
    public void El_catalogo_no_tiene_permisos_duplicados()
    {
        var distintos = Permissions.All.Distinct(StringComparer.Ordinal).Count();

        Assert.Equal(Permissions.All.Count, distintos);
    }

    [Fact]
    public void Todos_los_permisos_tienen_formato_recurso_punto_accion()
    {
        foreach (var permiso in Permissions.All)
        {
            Assert.Matches(new Regex("^[a-z]+\\.[a-z]+$"), permiso);
        }
    }

    [Fact]
    public void Cada_rol_del_sistema_solo_usa_permisos_del_catalogo()
    {
        foreach (var permisos in SystemRoles.DefaultPermissions.Values)
        {
            foreach (var permiso in permisos)
            {
                Assert.Contains(permiso, Permissions.All);
            }
        }
    }

    [Fact]
    public void El_administrador_tiene_todos_los_permisos()
    {
        var permisos = SystemRoles.DefaultPermissions[SystemRoles.Administrador];

        Assert.Equal(Permissions.All.Order(StringComparer.Ordinal), permisos.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Solo_existe_el_rol_administrador_ADR_0003()
    {
        // Si este test falla porque se agregó un rol, actualiza el ADR 0003 (nuevo ADR),
        // el seed de F6.1 y agrega las pruebas de mínimo privilegio del nuevo rol.
        var rol = Assert.Single(SystemRoles.DefaultPermissions.Keys);
        Assert.Equal(SystemRoles.Administrador, rol);
    }
}
