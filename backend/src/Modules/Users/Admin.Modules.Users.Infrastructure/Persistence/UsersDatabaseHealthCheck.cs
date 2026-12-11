using Admin.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Admin.Modules.Users.Infrastructure.Persistence;

/// <summary>
/// Reports connectivity of the Users database plus useful diagnostics:
/// provider, database name and migrations that exist in code but are not applied yet (-> Degraded).
/// </summary>
internal sealed class UsersDatabaseHealthCheck(UsersDbContext db, IOptions<DatabaseOptions> options) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var data = new Dictionary<string, object> { ["provider"] = options.Value.Provider.ToString() };

        try
        {
            if (!await db.Database.CanConnectAsync(cancellationToken))
            {
                return HealthCheckResult.Unhealthy("اتصال به دیتابیس برقرار نشد.", data: data);
            }

            data["database"] = db.Database.GetDbConnection().Database;

            var pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
            data["pendingMigrations"] = pending.Count;

            return pending.Count == 0
                ? HealthCheckResult.Healthy("دیتابیس در دسترس است و migration ها به‌روز هستند.", data)
                : HealthCheckResult.Degraded($"{pending.Count} migration اعمال‌نشده وجود دارد: {string.Join(", ", pending)}", data: data);
        }
        catch (Exception ex)
        {
            // The exception goes to the logs via the health check framework; the report only gets a generic message.
            return HealthCheckResult.Unhealthy("خطا در دسترسی به دیتابیس.", ex, data);
        }
    }
}
