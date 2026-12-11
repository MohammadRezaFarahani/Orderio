using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Abstractions;

internal static class UserMapping
{
    public static UserResponse ToResponse(this User user, IReadOnlyList<string> roles) =>
        new(user.TenantId, user.Id, user.Email ?? string.Empty, user.FirstName, user.LastName, user.IsActive, roles, user.CreatedAt, user.LastLoginAt);
}
