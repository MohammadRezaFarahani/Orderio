using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Authentication;
using Admin.Modules.Users.Domain.Tenants;
using Admin.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Admin.Modules.Users.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(UsersDbContext db, ILookupNormalizer normalizer) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = normalizer.NormalizeEmail(email);
        return db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalized, cancellationToken);
    }

    public void Remove(User user) => db.Users.Remove(user);
}

internal sealed class RefreshTokenRepository(UsersDbContext db) : IRefreshTokenRepository
{
    public async Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default) =>
        await db.RefreshTokens.AddAsync(token, cancellationToken);

    // The token hash is a high-entropy secret, so it is looked up across tenants; the caller then
    // switches to the token's tenant (this is how refresh/logout work without an X-Tenant header).
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        db.RefreshTokens.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var active = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in active)
        {
            token.Revoke(now);
        }
    }
}

internal sealed class TenantRepository(UsersDbContext db) : ITenantRepository
{
    public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        db.Tenants.AnyAsync(t => t.Code == code, cancellationToken);

    public void Add(Tenant tenant) => db.Tenants.Add(tenant);

    public async Task<IReadOnlyList<TenantResponse>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Tenants.AsNoTracking()
            .OrderBy(t => t.Code)
            .Select(t => new TenantResponse(t.Id, t.Code, t.Name, t.IsActive, t.CreatedAt))
            .ToListAsync(cancellationToken);
}
