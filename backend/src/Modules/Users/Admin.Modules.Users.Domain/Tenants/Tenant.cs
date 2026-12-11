using Admin.BuildingBlocks.Domain;

namespace Admin.Modules.Users.Domain.Tenants;

public sealed class Tenant : Entity<Guid>
{
    public const string SystemCode = "system";

    private Tenant()
    {
    }

    /// <summary>Unique, lowercase, url-safe identifier (sent by clients in the X-Tenant header).</summary>
    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public DateTimeOffset CreatedAt { get; private set; }

    public static Tenant Create(string code, string name, DateTimeOffset now) =>
        new()
        {
            Id = Guid.CreateVersion7(),
            Code = code.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            IsActive = true,
            CreatedAt = now,
        };

    public void SetActive(bool isActive) => IsActive = isActive;
}
