using Admin.Modules.Users.Domain.Authentication;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.UnitTests.Domain;

public class UserTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly Guid TenantId = Guid.NewGuid();

    [Fact]
    public void Create_assigns_tenant_and_raises_registered_event()
    {
        var user = User.Create(TenantId, "a@b.com", " Ali ", " Rezaei ", Now);

        Assert.Equal(TenantId, user.TenantId);
        Assert.Equal("a@b.com", user.UserName);
        Assert.Equal("Ali", user.FirstName);
        Assert.True(user.IsActive);
        Assert.NotEqual(Guid.Empty, user.Id);

        var evt = Assert.IsType<UserRegisteredDomainEvent>(Assert.Single(user.DomainEvents));
        Assert.Equal(user.Id, evt.UserId);
    }

    [Fact]
    public void ClearDomainEvents_empties_the_list()
    {
        var user = User.Create(TenantId, "a@b.com", "A", "B", Now);
        user.ClearDomainEvents();
        Assert.Empty(user.DomainEvents);
    }

    [Fact]
    public void SetActive_only_touches_UpdatedAt_when_state_changes()
    {
        var user = User.Create(TenantId, "a@b.com", "A", "B", Now);

        user.SetActive(true, Now.AddHours(1));
        Assert.Null(user.UpdatedAt);

        user.SetActive(false, Now.AddHours(2));
        Assert.False(user.IsActive);
        Assert.Equal(Now.AddHours(2), user.UpdatedAt);
    }

    [Fact]
    public void RefreshToken_is_active_until_revoked_or_expired()
    {
        var token = RefreshToken.Create(TenantId, Guid.NewGuid(), "hash", Now.AddDays(1), Now);

        Assert.True(token.IsActive(Now));
        Assert.False(token.IsActive(Now.AddDays(2)));

        token.Revoke(Now, "next");
        Assert.True(token.IsRevoked);
        Assert.False(token.IsActive(Now));
        Assert.Equal("next", token.ReplacedByTokenHash);

        token.Revoke(Now.AddHours(1), "other"); // idempotent
        Assert.Equal(Now, token.RevokedAt);
        Assert.Equal("next", token.ReplacedByTokenHash);
    }
}
