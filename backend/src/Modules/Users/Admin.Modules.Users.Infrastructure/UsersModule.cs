using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Infrastructure;
using Admin.BuildingBlocks.Infrastructure.Persistence;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;
using Admin.Modules.Users.Infrastructure.Authentication;
using Admin.Modules.Users.Infrastructure.Identity;
using Admin.Modules.Users.Infrastructure.Persistence;
using Admin.Modules.Users.Infrastructure.Persistence.Repositories;
using Admin.Modules.Users.Infrastructure.Seeding;
using Admin.Modules.Users.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Admin.Modules.Users.Infrastructure;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructureBuildingBlocks(configuration);

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<SeedOptions>().Bind(configuration.GetSection(SeedOptions.SectionName));

        services.AddDbContext<UsersDbContext>((sp, builder) =>
        {
            builder.UseConfiguredDatabase(sp.GetRequiredService<IOptions<DatabaseOptions>>().Value, UsersDbContext.Schema);
            builder.AddInterceptors(sp.GetModuleInterceptors());
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UsersDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserQueries, UserQueries>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<ITenantResolver, TenantResolver>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<UsersDataSeeder>();

        services.AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;

                // Keep in sync with PasswordRules in the application layer.
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<Role>()
            .AddEntityFrameworkStores<UsersDbContext>()
            .AddDefaultTokenProviders();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.ConfigureOptions<ConfigureJwtBearerOptions>();
        services.AddAuthorization();

        services.AddHealthChecks().AddCheck<UsersDatabaseHealthCheck>("users-db", tags: ["ready", "db"]);

        return services;
    }

    /// <summary>Applies migrations (if enabled) and seeds initial data. Call once at startup.</summary>
    public static async Task InitializeUsersModuleAsync(this IServiceProvider rootProvider, CancellationToken cancellationToken = default)
    {
        using (var scope = rootProvider.CreateScope())
        {
            await scope.ServiceProvider.MigrateIfEnabledAsync<UsersDbContext>(cancellationToken);
        }

        using var seedScope = rootProvider.CreateScope();
        await seedScope.ServiceProvider.GetRequiredService<UsersDataSeeder>().SeedAsync(cancellationToken);
    }
}
