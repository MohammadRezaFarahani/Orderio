using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Admin.BuildingBlocks.Infrastructure.Persistence;

public static class DatabaseExtensions
{
    // Migrations live in dedicated assemblies (one per provider) so the same DbContext
    // can target SQL Server and PostgreSQL without migration conflicts.
    public const string SqlServerMigrationsAssembly = "Admin.Migrations.SqlServer";
    public const string PostgreSqlMigrationsAssembly = "Admin.Migrations.PostgreSql";

    public const string MigrationsHistoryTable = "__EFMigrationsHistory";

    public static IServiceCollection AddDatabaseOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString), "Database connection string is missing.")
            .ValidateOnStart();

        return services;
    }

    public static DbContextOptionsBuilder UseConfiguredDatabase(
        this DbContextOptionsBuilder builder,
        DatabaseOptions options,
        string migrationsHistorySchema)
    {
        switch (options.Provider)
        {
            case DatabaseProvider.SqlServer:
                builder.UseSqlServer(options.ConnectionString, sql => sql
                    .MigrationsAssembly(SqlServerMigrationsAssembly)
                    .MigrationsHistoryTable(MigrationsHistoryTable, migrationsHistorySchema));
                break;

            case DatabaseProvider.PostgreSql:
                builder.UseNpgsql(options.ConnectionString, npgsql => npgsql
                    .MigrationsAssembly(PostgreSqlMigrationsAssembly)
                    .MigrationsHistoryTable(MigrationsHistoryTable, migrationsHistorySchema))
                    .UseSnakeCaseNamingConvention();
                break;

            default:
                throw new NotSupportedException($"Unsupported database provider '{options.Provider}'.");
        }

        builder.EnableSensitiveDataLogging(options.EnableSensitiveDataLogging);

        // Global query filters on the "required" side of Identity's join entities are intentional here.
        builder.ConfigureWarnings(w => w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));

        return builder;
    }

    /// <summary>Applies pending migrations of <typeparamref name="TContext"/> when enabled in configuration.</summary>
    public static async Task MigrateIfEnabledAsync<TContext>(this IServiceProvider services, CancellationToken cancellationToken = default)
        where TContext : DbContext
    {
        var options = services.GetRequiredService<IOptions<DatabaseOptions>>().Value;
        if (!options.ApplyMigrationsOnStartup)
        {
            return;
        }

        var context = services.GetRequiredService<TContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
