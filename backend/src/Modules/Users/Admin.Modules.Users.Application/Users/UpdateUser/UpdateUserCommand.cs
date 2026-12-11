using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Users;

public sealed record UpdateUserCommand(
    Guid ActorId,
    Guid UserId,
    string FirstName,
    string LastName,
    bool IsActive,
    IReadOnlyCollection<string> Roles) : ICommand<UserResponse>;
