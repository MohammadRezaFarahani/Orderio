using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Users;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserResponse>;
