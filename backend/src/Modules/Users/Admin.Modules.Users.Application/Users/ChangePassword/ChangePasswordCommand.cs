using Admin.BuildingBlocks.Application.Messaging;

namespace Admin.Modules.Users.Application.Users;

public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword) : ICommand;
