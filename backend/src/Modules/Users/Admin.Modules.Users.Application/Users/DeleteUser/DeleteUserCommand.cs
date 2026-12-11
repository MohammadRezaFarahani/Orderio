using Admin.BuildingBlocks.Application.Messaging;

namespace Admin.Modules.Users.Application.Users;

public sealed record DeleteUserCommand(Guid ActorId, Guid UserId) : ICommand;
