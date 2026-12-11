using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Users;

public sealed record CreateUserCommand(string Email, string Password, string FirstName, string LastName, IReadOnlyCollection<string> Roles)
    : ICommand<UserResponse>;
