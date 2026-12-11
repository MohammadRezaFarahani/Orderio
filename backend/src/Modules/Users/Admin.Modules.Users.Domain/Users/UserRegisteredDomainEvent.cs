using Admin.BuildingBlocks.Domain;

namespace Admin.Modules.Users.Domain.Users;

public sealed record UserRegisteredDomainEvent(Guid UserId, string Email) : DomainEvent;
