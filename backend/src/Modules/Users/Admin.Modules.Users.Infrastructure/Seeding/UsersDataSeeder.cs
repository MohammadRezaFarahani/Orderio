using Admin.BuildingBlocks.Application.Abstractions;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Domain.Tenants;
using Admin.Modules.Users.Domain.Users;
using Admin.Modules.Users.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Admin.Modules.Users.Infrastructure.Seeding;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public bool Enabled { get; set; }

    public SeedUser SuperAdmin { get; set; } = new();

    public SeedTenant DefaultTenant { get; set; } = new();

    public sealed class SeedUser
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string FirstName { get; set; } = "System";

        public string LastName { get; set; } = "Administrator";
    }

    public sealed class SeedTenant
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public SeedUser Admin { get; set; } = new();
    }
}

internal sealed class UsersDataSeeder(IServiceProvider rootProvider, IOptions<SeedOptions> options, ILogger<UsersDataSeeder> logger)
{
    private readonly SeedOptions _options = options.Value;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return;
        }

        // System tenant + platform SuperAdmin.
        if (!string.IsNullOrWhiteSpace(_options.SuperAdmin.Email))
        {
            await EnsureUserAsync(Tenant.SystemCode, "System", _options.SuperAdmin, Roles.SuperAdmin, cancellationToken);
        }

        // Optional default tenant + its Admin (handy for development).
        if (!string.IsNullOrWhiteSpace(_options.DefaultTenant.Code) && !string.IsNullOrWhiteSpace(_options.DefaultTenant.Admin.Email))
        {
            await EnsureUserAsync(
                _options.DefaultTenant.Code,
                _options.DefaultTenant.Name,
                _options.DefaultTenant.Admin,
                Roles.Admin,
                cancellationToken);
        }
    }

    private async Task EnsureUserAsync(string tenantCode, string tenantName, SeedOptions.SeedUser seed, string role, CancellationToken cancellationToken)
    {
        // A fresh scope per tenant keeps the (scoped) tenant context isolated.
        using var scope = rootProvider.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<UsersDbContext>();
        var time = sp.GetRequiredService<TimeProvider>();

        var code = tenantCode.Trim().ToLowerInvariant();
        var tenant = await db.Tenants.FirstOrDefaultAsync(t => t.Code == code, cancellationToken);
        if (tenant is null)
        {
            tenant = Tenant.Create(code, string.IsNullOrWhiteSpace(tenantName) ? code : tenantName, time.GetUtcNow());
            db.Tenants.Add(tenant);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded tenant {TenantCode}", code);
        }

        sp.GetRequiredService<ITenantContextSetter>().Set(tenant.Id);

        if (await sp.GetRequiredService<IUserRepository>().GetByEmailAsync(seed.Email, cancellationToken) is not null)
        {
            return;
        }

        var user = User.Create(tenant.Id, seed.Email, seed.FirstName, seed.LastName, time.GetUtcNow());
        var result = await sp.GetRequiredService<IIdentityService>().CreateAsync(user, seed.Password, [role], cancellationToken);

        if (result.IsFailure)
        {
            logger.LogError("Could not seed {Role} {Email} in tenant {TenantCode}: {Error}", role, seed.Email, code, result.Error.Code);
            return;
        }

        logger.LogInformation("Seeded {Role} {Email} in tenant {TenantCode}", role, seed.Email, code);
    }
}
