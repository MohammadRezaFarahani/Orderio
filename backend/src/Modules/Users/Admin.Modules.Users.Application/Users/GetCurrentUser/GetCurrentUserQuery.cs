using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Users;

public sealed record GetCurrentUserQuery(Guid UserId) : IQuery<UserResponse>;
