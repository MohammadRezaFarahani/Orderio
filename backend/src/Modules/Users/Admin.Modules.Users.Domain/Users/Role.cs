using Microsoft.AspNetCore.Identity;

namespace Admin.Modules.Users.Domain.Users;

public sealed class Role : IdentityRole<Guid>
{
    // Required by EF Core / Identity.
    private Role()
    {
    }

    public static Role Create(string name) => new() { Id = Guid.CreateVersion7(), Name = name };
}
