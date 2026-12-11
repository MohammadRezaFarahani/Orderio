using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class LoginCommandHandler(
    IIdentityService identity,
    ITenantContext tenant,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<LoginCommand, AuthResponse>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        if (tenant.RequireTenant() is { IsFailure: true } missingTenant)
        {
            return Result.Failure<AuthResponse>(missingTenant.Error);
        }

        var validation = await identity.ValidateCredentialsAsync(request.Email.Trim(), request.Password, cancellationToken);
        if (validation.IsFailure)
        {
            return Result.Failure<AuthResponse>(validation.Error);
        }

        var user = validation.Value;
        var now = timeProvider.GetUtcNow();
        var roles = await identity.GetRolesAsync(user, cancellationToken);

        user.RecordLogin(now);
        var (response, _) = await TokenIssuer.IssueAsync(user, roles, tokenService, refreshTokens, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }
}
