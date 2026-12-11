namespace Admin.BuildingBlocks.Domain;

/// <summary>Marks an entity that belongs to exactly one tenant (shared-database multi-tenancy).</summary>
public interface ITenantEntity
{
    Guid TenantId { get; }
}
