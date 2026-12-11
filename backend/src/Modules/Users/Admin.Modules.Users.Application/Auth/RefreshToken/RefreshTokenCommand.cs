using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Auth;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthResponse>;
