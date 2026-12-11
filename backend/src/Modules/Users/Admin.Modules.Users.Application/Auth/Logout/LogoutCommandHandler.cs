using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokens,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    ITenantContextSetter tenantSetter,
    TimeProvider timeProvider) : ICommandHandler<LogoutCommand>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var stored = await refreshTokens.GetByHashAsync(tokenService.HashRefreshToken(request.RefreshToken), cancellationToken);

        // Idempotent: unknown tokens are treated as already logged out.
        if (stored is not null)
        {
            tenantSetter.Set(stored.TenantId);
            stored.Revoke(timeProvider.GetUtcNow());
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
