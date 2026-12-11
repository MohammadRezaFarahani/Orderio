using Admin.BuildingBlocks.Domain;
using Microsoft.AspNetCore.Identity;

namespace Admin.Modules.Users.Domain.Users;

/// <summary>
/// User aggregate. Inherits <see cref="IdentityUser{TKey}"/> (pragmatic trade-off) so ASP.NET Core Identity
/// can manage credentials; all business state changes go through the methods below.
/// </summary>
public sealed class User : IdentityUser<Guid>, IHasDomainEvents, ITenantEntity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    // Required by EF Core / Identity.
    private User()
    {
    }

    public Guid TenantId { get; private set; }

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public bool IsActive { get; private set; } = true;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public DateTimeOffset? LastLoginAt { get; private set; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public string FullName => $"{FirstName} {LastName}".Trim();

    public static User Create(Guid tenantId, string email, string firstName, string lastName, DateTimeOffset now)
    {
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            Email = email,
            UserName = email,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            IsActive = true,
            CreatedAt = now,
        };

        user._domainEvents.Add(new UserRegisteredDomainEvent(user.Id, email));

        return user;
    }

    public void UpdateProfile(string firstName, string lastName, DateTimeOffset now)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        UpdatedAt = now;
    }

    public void SetActive(bool isActive, DateTimeOffset now)
    {
        if (IsActive == isActive)
        {
            return;
        }

        IsActive = isActive;
        UpdatedAt = now;
    }

    public void RecordLogin(DateTimeOffset now) => LastLoginAt = now;

    public void ClearDomainEvents() => _domainEvents.Clear();
}
