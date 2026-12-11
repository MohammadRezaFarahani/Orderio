using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Users;

internal sealed class GetCurrentUserQueryHandler(IUserQueries queries) : IQueryHandler<GetCurrentUserQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await queries.GetByIdAsync(request.UserId, cancellationToken);
        return user is null ? Result.Failure<UserResponse>(UserErrors.NotFound) : user;
    }
}
