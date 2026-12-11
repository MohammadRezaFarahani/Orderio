using Admin.BuildingBlocks.Application.Models;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Domain.Authentication;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    void Remove(User user);
}

/// <summary>Read side (projections straight to DTOs, no tracking).</summary>
public interface IUserQueries
{
    Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedList<UserResponse>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default);
}

/// <summary>Credential/role management (backed by ASP.NET Core Identity).</summary>
public interface IIdentityService
{
    Task<Result> CreateAsync(User user, string password, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default);

    Task<Result<User>> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolesAsync(User user, CancellationToken cancellationToken = default);

    Task<Result> SetRolesAsync(User user, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(User user, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);

public sealed record NewRefreshToken(string RawValue, string Hash, DateTimeOffset ExpiresAt);

public interface ITokenService
{
    AccessToken CreateAccessToken(User user, IReadOnlyCollection<string> roles);

    NewRefreshToken CreateRefreshToken();

    string HashRefreshToken(string rawToken);
}

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default);

    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default);
}

public sealed record UserResponse(
    Guid TenantId,
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    bool IsActive,
    IReadOnlyList<string> Roles,
    DateTimeOffset CreatedAt,
    DateTimeOffset? LastLoginAt);

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);

public sealed record TenantResponse(Guid Id, string Code, string Name, bool IsActive, DateTimeOffset CreatedAt);

public interface ITenantRepository
{
    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

    void Add(Domain.Tenants.Tenant tenant);

    Task<IReadOnlyList<TenantResponse>> ListAsync(CancellationToken cancellationToken = default);
}
