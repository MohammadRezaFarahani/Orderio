using Admin.BuildingBlocks.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;
using Microsoft.Extensions.Logging;

namespace Admin.Modules.Users.Infrastructure.Events;

/// <summary>Example domain event handler (replace with e.g. sending a welcome email).</summary>
internal sealed class UserRegisteredDomainEventHandler(ILogger<UserRegisteredDomainEventHandler> logger)
    : IDomainEventHandler<UserRegisteredDomainEvent>
{
    public Task Handle(UserRegisteredDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("User {UserId} registered ({Email})", domainEvent.UserId, domainEvent.Email);
        return Task.CompletedTask;
    }
}
