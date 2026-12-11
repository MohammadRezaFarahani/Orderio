namespace Admin.Modules.Users.Domain;

public static class Roles
{
    /// <summary>Platform operator (lives in the "system" tenant). Can provision tenants.</summary>
    public const string SuperAdmin = "SuperAdmin";

    /// <summary>Tenant administrator. Manages users of its own tenant only.</summary>
    public const string Admin = "Admin";

    public const string User = "User";

    /// <summary>All roles that exist (seeded by migrations).</summary>
    public static readonly IReadOnlyCollection<string> All = [SuperAdmin, Admin, User];

    /// <summary>Roles a tenant admin is allowed to assign.</summary>
    public static readonly IReadOnlyCollection<string> Assignable = [Admin, User];
}
