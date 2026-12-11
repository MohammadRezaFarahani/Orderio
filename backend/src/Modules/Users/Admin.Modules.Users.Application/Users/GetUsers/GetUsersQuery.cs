using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Application.Models;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Users;

public sealed record GetUsersQuery(string? Search, int Page = 1, int PageSize = 20) : IQuery<PagedList<UserResponse>>;
