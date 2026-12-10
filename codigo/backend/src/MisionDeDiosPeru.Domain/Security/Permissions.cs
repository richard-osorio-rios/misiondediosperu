namespace MisionDeDiosPeru.Domain.Security;

/// <summary>
/// Catálogo de permisos del sistema: fuente de verdad del RBAC.
/// El código autoriza SIEMPRE por permiso, nunca por nombre de rol.
/// </summary>
public static class Permissions
{
    public static class Campaigns
    {
        public const string Read = "campaigns.read";
        public const string Write = "campaigns.write";
        public const string Publish = "campaigns.publish";
        public const string Delete = "campaigns.delete";
    }

    public static class Media
    {
        public const string Upload = "media.upload";
        public const string Delete = "media.delete";
    }

    public static class Sponsors
    {
        public const string Read = "sponsors.read";
        public const string Manage = "sponsors.manage";
    }

    public static class SiteConfig
    {
        public const string Write = "siteconfig.write";
    }

    public static class Users
    {
        public const string Manage = "users.manage";
    }

    public static class Audit
    {
        public const string Read = "audit.read";
    }

    /// <summary>Todos los permisos. Se sincroniza con la tabla app.permission (F6).</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Campaigns.Read,
        Campaigns.Write,
        Campaigns.Publish,
        Campaigns.Delete,
        Media.Upload,
        Media.Delete,
        Sponsors.Read,
        Sponsors.Manage,
        SiteConfig.Write,
        Users.Manage,
        Audit.Read,
    ];
}
