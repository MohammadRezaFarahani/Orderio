using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Auth;

public sealed record LoginCommand(string Email, string Password) : ICommand<AuthResponse>;
