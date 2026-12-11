using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admin.Modules.Users.Infrastructure.Persistence.Configurations;

internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    // Fixed ids/stamps so migrations are deterministic. Roles are global (not tenant-specific).
    public static readonly Guid SuperAdminId = Guid.Parse("0197c6a0-0000-7000-8000-000000000001");
    public static readonly Guid AdminId = Guid.Parse("0197c6a0-0000-7000-8000-000000000002");
    public static readonly Guid UserId = Guid.Parse("0197c6a0-0000-7000-8000-000000000003");

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasData(
            new { Id = SuperAdminId, Name = Roles.SuperAdmin, NormalizedName = Roles.SuperAdmin.ToUpperInvariant(), ConcurrencyStamp = "role-superadmin-v1" },
            new { Id = AdminId, Name = Roles.Admin, NormalizedName = Roles.Admin.ToUpperInvariant(), ConcurrencyStamp = "role-admin-v1" },
            new { Id = UserId, Name = Roles.User, NormalizedName = Roles.User.ToUpperInvariant(), ConcurrencyStamp = "role-user-v1" });
    }
}
