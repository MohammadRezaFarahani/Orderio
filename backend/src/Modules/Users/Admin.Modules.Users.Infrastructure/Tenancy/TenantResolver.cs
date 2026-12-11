using Admin.BuildingBlocks.Application.Abstractions;
using Admin.Modules.Users.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Admin.Modules.Users.Infrastructure.Tenancy;

internal sealed class TenantResolver(UsersDbContext db, IMemoryCache cache) : ITenantResolver
{
    private static readonly TimeSpan Found = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan NotFound = TimeSpan.FromSeconds(30);

    public async Task<Guid?> ResolveByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToLowerInvariant();
        var key = $"tenant:{normalized}";

        if (cache.TryGetValue(key, out Guid? cached))
        {
            return cached;
        }

        var id = await db.Tenants
            .Where(t => t.Code == normalized && t.IsActive)
            .Select(t => (Guid?)t.Id)
            .FirstOrDefaultAsync(cancellationToken);

        cache.Set(key, id, id is null ? NotFound : Found);
        return id;
    }
}
