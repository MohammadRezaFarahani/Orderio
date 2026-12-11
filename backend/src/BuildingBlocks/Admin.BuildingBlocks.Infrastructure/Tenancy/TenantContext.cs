using Admin.BuildingBlocks.Application.Abstractions;

namespace Admin.BuildingBlocks.Infrastructure.Tenancy;

/// <summary>Scoped holder of the current tenant (one instance per request / DI scope).</summary>
internal sealed class TenantContext : ITenantContext, ITenantContextSetter
{
    public Guid? TenantId { get; private set; }

    public void Set(Guid tenantId) => TenantId = tenantId;
}
