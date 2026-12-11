using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Application.Models;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Users;

internal sealed class GetUsersQueryHandler(IUserQueries queries) : IQueryHandler<GetUsersQuery, PagedList<UserResponse>>
{
    public async Task<Result<PagedList<UserResponse>>> Handle(GetUsersQuery request, CancellationToken cancellationToken) =>
        await queries.GetPagedAsync(request.Search, request.Page, request.PageSize, cancellationToken);
}
