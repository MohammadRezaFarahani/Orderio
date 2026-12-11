using Admin.BuildingBlocks.Application.Messaging;

namespace Admin.Modules.Users.Application.Auth;

public sealed record LogoutCommand(string RefreshToken) : ICommand;
