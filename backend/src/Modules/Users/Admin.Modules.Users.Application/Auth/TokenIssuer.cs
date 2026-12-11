using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Authentication;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Auth;

internal static class TokenIssuer
{
    public static async Task<(AuthResponse Response, string RefreshTokenHash)> IssueAsync(
        User user,
        IReadOnlyCollection<string> roles,
        ITokenService tokenService,
        IRefreshTokenRepository refreshTokens,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var access = tokenService.CreateAccessToken(user, roles);
        var refresh = tokenService.CreateRefreshToken();

        await refreshTokens.AddAsync(RefreshToken.Create(user.TenantId, user.Id, refresh.Hash, refresh.ExpiresAt, now), cancellationToken);

        return (new AuthResponse(access.Value, access.ExpiresAt, refresh.RawValue, refresh.ExpiresAt), refresh.Hash);
    }
}
