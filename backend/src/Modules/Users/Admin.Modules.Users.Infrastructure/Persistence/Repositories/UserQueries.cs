using Admin.BuildingBlocks.Application.Models;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Admin.Modules.Users.Infrastructure.Persistence.Repositories;

internal sealed class UserQueries(UsersDbContext db) : IUserQueries
{
    public async Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var roles = await RolesOf([id], cancellationToken);
        return Map(user, roles);
    }

    public async Task<PagedList<UserResponse>> GetPagedAsync(string? search, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                (u.Email != null && u.Email.ToLower().Contains(term))
                || u.FirstName.ToLower().Contains(term)
                || u.LastName.ToLower().Contains(term));
        }

        var total = await query.CountAsync(cancellationToken);
        var users = await query
            .OrderBy(u => u.Email).ThenBy(u => u.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var roles = await RolesOf(users.Select(u => u.Id).ToList(), cancellationToken);
        return new PagedList<UserResponse>(users.Select(u => Map(u, roles)).ToList(), page, pageSize, total);
    }

    private async Task<ILookup<Guid, string>> RolesOf(List<Guid> userIds, CancellationToken cancellationToken)
    {
        var rows = await (
            from ur in db.UserRoles
            join r in db.Roles on ur.RoleId equals r.Id
            where userIds.Contains(ur.UserId)
            select new { ur.UserId, RoleName = r.Name! })
            .ToListAsync(cancellationToken);

        return rows.ToLookup(x => x.UserId, x => x.RoleName);
    }

    private static UserResponse Map(User u, ILookup<Guid, string> roles) =>
        new(u.TenantId, u.Id, u.Email ?? string.Empty, u.FirstName, u.LastName, u.IsActive,
            roles[u.Id].Order().ToList(), u.CreatedAt, u.LastLoginAt);
}
