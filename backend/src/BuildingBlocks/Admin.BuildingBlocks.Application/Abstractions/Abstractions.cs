using Admin.BuildingBlocks.Domain;

namespace Admin.BuildingBlocks.Application.Abstractions;

public interface IDomainEventHandler<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}

/// <summary>The tenant of the current request/operation. <c>null</c> means "no tenant resolved".</summary>
public interface ITenantContext
{
    Guid? TenantId { get; }
}

public interface ITenantContextSetter
{
    void Set(Guid tenantId);
}

/// <summary>Maps a tenant code (e.g. the <c>X-Tenant</c> header) to its id. Returns null if unknown or inactive.</summary>
public interface ITenantResolver
{
    Task<Guid?> ResolveByCodeAsync(string code, CancellationToken cancellationToken = default);
}
