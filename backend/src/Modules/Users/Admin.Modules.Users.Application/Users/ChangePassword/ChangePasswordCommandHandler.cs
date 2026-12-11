using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Users;

internal sealed class ChangePasswordCommandHandler(
    IUserRepository users,
    IIdentityService identity,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<ChangePasswordCommand>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound);
        }

        var result = await identity.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword, cancellationToken);
        if (result.IsFailure)
        {
            return result;
        }

        // Sign out everywhere after a password change.
        await refreshTokens.RevokeAllForUserAsync(user.Id, timeProvider.GetUtcNow(), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
