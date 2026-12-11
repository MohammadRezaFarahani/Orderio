using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Users;

internal sealed class UpdateUserCommandHandler(
    IUserRepository users,
    IIdentityService identity,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<UpdateUserCommand, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<UserResponse>(UserErrors.NotFound);
        }

        var roles = request.Roles.Distinct().ToArray();

        // An admin must not lock themselves out.
        if (request.ActorId == request.UserId && (!request.IsActive || !roles.Contains(Roles.Admin)))
        {
            return Result.Failure<UserResponse>(UserErrors.CannotModifySelf);
        }

        var now = timeProvider.GetUtcNow();
        user.UpdateProfile(request.FirstName, request.LastName, now);
        user.SetActive(request.IsActive, now);

        if (!request.IsActive)
        {
            await refreshTokens.RevokeAllForUserAsync(user.Id, now, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var rolesResult = await identity.SetRolesAsync(user, roles, cancellationToken);
        return rolesResult.IsFailure ? Result.Failure<UserResponse>(rolesResult.Error) : user.ToResponse(roles);
    }
}
