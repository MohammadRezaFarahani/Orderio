using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Admin.BuildingBlocks.Infrastructure.Tenancy;

/// <summary>
/// Defence in depth: refuses to insert/modify/delete a tenant-owned entity that belongs to a tenant
/// other than the current one (a bug here would otherwise silently write cross-tenant data).
/// </summary>
internal sealed class TenantWriteGuardInterceptor(ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Guard(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Guard(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Guard(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<ITenantEntity>())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
            {
                continue;
            }

            if (tenantContext.TenantId is not { } current)
            {
                throw new InvalidOperationException(
                    $"Cannot save '{entry.Entity.GetType().Name}' without a tenant context.");
            }

            if (entry.Entity.TenantId != current)
            {
                throw new InvalidOperationException(
                    $"Cross-tenant write blocked for '{entry.Entity.GetType().Name}' (entity tenant {entry.Entity.TenantId}, current tenant {current}).");
            }
        }
    }
}
