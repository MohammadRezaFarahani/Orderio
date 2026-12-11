using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Admin.BuildingBlocks.Infrastructure.DomainEvents;

/// <summary>Publishes domain events raised by tracked aggregates after a successful SaveChanges.</summary>
internal sealed class DispatchDomainEventsInterceptor(IDomainEventDispatcher dispatcher) : SaveChangesInterceptor
{
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context)
        {
            var aggregates = context.ChangeTracker.Entries<IHasDomainEvents>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Count > 0)
                .ToArray();

            var events = aggregates.SelectMany(a => a.DomainEvents).ToArray();
            foreach (var aggregate in aggregates)
            {
                aggregate.ClearDomainEvents();
            }

            await dispatcher.DispatchAsync(events, cancellationToken);
        }

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }
}
