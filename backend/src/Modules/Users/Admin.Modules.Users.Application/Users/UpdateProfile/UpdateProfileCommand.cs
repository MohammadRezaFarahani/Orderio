using Admin.BuildingBlocks.Application.Messaging;

namespace Admin.Modules.Users.Application.Users;

public sealed record UpdateProfileCommand(Guid UserId, string FirstName, string LastName) : ICommand;
