using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Auth;

public sealed record RegisterCommand(string Email, string Password, string FirstName, string LastName) : ICommand<UserResponse>;
