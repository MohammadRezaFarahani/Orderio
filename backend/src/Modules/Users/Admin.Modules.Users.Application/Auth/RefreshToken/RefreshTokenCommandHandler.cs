using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class RefreshTokenCommandHandler(
    IRefreshTokenRepository refreshTokens,
    IUserRepository users,
    IIdentityService identity,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    ITenantContextSetter tenantSetter,
    TimeProvider timeProvider) : ICommandHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var hash = tokenService.HashRefreshToken(request.RefreshToken);
        var stored = await refreshTokens.GetByHashAsync(hash, cancellationToken);

        if (stored is null)
        {
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);
        }

        // The refresh token itself identifies the tenant (no X-Tenant header needed).
        tenantSetter.Set(stored.TenantId);

        if (stored.IsRevoked)
        {
            // A revoked token was presented again => possible theft. Kill every session of this user.
            await refreshTokens.RevokeAllForUserAsync(stored.UserId, now, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);
        }

        if (!stored.IsActive(now))
        {
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);
        }

        var user = await users.GetByIdAsync(stored.UserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return Result.Failure<AuthResponse>(UserErrors.Inactive);
        }

        var roles = await identity.GetRolesAsync(user, cancellationToken);
        var (response, newHash) = await TokenIssuer.IssueAsync(user, roles, tokenService, refreshTokens, now, cancellationToken);

        stored.Revoke(now, newHash);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }
}
