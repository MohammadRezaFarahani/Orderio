using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Infrastructure.Persistence;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Authentication;
using Admin.Modules.Users.Domain.Tenants;
using Admin.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Admin.Modules.Users.Infrastructure.Persistence;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options, ITenantContext tenantContext)
    : IdentityDbContext<User, Role, Guid>(options), IUnitOfWork
{
    public const string Schema = "users";

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    // Read by the global query filters; EF re-evaluates it per DbContext instance (= per request).
    private Guid? CurrentTenantId => tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(Schema);

        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");

        builder.ApplyConfigurationsFromAssembly(typeof(UsersDbContext).Assembly);
        builder.ApplySnakeCaseTableNames(Database);

        // Tenant isolation. Fail-closed: with no tenant in context nothing is visible.
        builder.Entity<User>().HasQueryFilter(u => u.TenantId == CurrentTenantId);
        builder.Entity<RefreshToken>().HasQueryFilter(t => t.TenantId == CurrentTenantId);
    }
}
