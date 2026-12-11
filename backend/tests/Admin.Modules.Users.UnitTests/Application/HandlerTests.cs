using Admin.BuildingBlocks.Application.Abstractions;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Application.Auth;
using Admin.Modules.Users.Application.Users;
using Admin.Modules.Users.Domain.Authentication;
using Admin.Modules.Users.Domain.Tenants;
using Admin.Modules.Users.Domain.Users;
using NSubstitute;

namespace Admin.Modules.Users.UnitTests.Application;

public class HandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private readonly TimeProvider _time = new FixedTimeProvider(Now);

    [Fact]
    public async Task Login_without_tenant_fails_before_touching_credentials()
    {
        var identity = Substitute.For<IIdentityService>();
        var tenant = Substitute.For<ITenantContext>();
        tenant.TenantId.Returns((Guid?)null);

        var handler = new LoginCommandHandler(
            identity, tenant, Substitute.For<ITokenService>(), Substitute.For<IRefreshTokenRepository>(), Substitute.For<IUnitOfWork>(), _time);

        var result = await handler.Handle(new LoginCommand("a@b.com", "x"), default);

        Assert.Equal(TenantErrors.Required, result.Error);
        await identity.DidNotReceiveWithAnyArgs().ValidateCredentialsAsync(default!, default!, default);
    }

    [Fact]
    public async Task Register_rejects_duplicate_email_in_same_tenant()
    {
        var tenant = Substitute.For<ITenantContext>();
        var tenantId = Guid.NewGuid();
        tenant.TenantId.Returns(tenantId);
        var users = Substitute.For<IUserRepository>();
        users.GetByEmailAsync("a@b.com", Arg.Any<CancellationToken>())
            .Returns(User.Create(tenantId, "a@b.com", "A", "B", Now));

        var handler = new RegisterCommandHandler(users, Substitute.For<IIdentityService>(), tenant, _time);

        var result = await handler.Handle(new RegisterCommand("a@b.com", "Passw0rd1", "A", "B"), default);

        Assert.Equal(UserErrors.EmailAlreadyExists, result.Error);
    }

    [Fact]
    public async Task Refresh_with_revoked_token_revokes_all_sessions_and_switches_to_token_tenant()
    {
        var tenantId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var stored = RefreshToken.Create(tenantId, userId, "hash", Now.AddDays(1), Now);
        stored.Revoke(Now);

        var tokens = Substitute.For<IRefreshTokenRepository>();
        tokens.GetByHashAsync("hash", Arg.Any<CancellationToken>()).Returns(stored);
        var tokenService = Substitute.For<ITokenService>();
        tokenService.HashRefreshToken("raw").Returns("hash");
        var setter = Substitute.For<ITenantContextSetter>();
        var uow = Substitute.For<IUnitOfWork>();

        var handler = new RefreshTokenCommandHandler(
            tokens, Substitute.For<IUserRepository>(), Substitute.For<IIdentityService>(), tokenService, uow, setter, _time);

        var result = await handler.Handle(new RefreshTokenCommand("raw"), default);

        Assert.Equal(UserErrors.InvalidCredentials, result.Error);
        setter.Received(1).Set(tenantId);
        await tokens.Received(1).RevokeAllForUserAsync(userId, Now, Arg.Any<CancellationToken>());
        await uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Admin_cannot_delete_self()
    {
        var id = Guid.NewGuid();
        var handler = new DeleteUserCommandHandler(Substitute.For<IUserRepository>(), Substitute.For<IUnitOfWork>());

        var result = await handler.Handle(new DeleteUserCommand(id, id), default);

        Assert.Equal(UserErrors.CannotModifySelf, result.Error);
    }

    [Fact]
    public async Task Admin_cannot_deactivate_self()
    {
        var id = Guid.NewGuid();
        var users = Substitute.For<IUserRepository>();
        users.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(User.Create(Guid.NewGuid(), "a@b.com", "A", "B", Now));

        var handler = new UpdateUserCommandHandler(
            users, Substitute.For<IIdentityService>(), Substitute.For<IRefreshTokenRepository>(), Substitute.For<IUnitOfWork>(), _time);

        var result = await handler.Handle(new UpdateUserCommand(id, id, "A", "B", false, ["Admin"]), default);

        Assert.Equal(UserErrors.CannotModifySelf, result.Error);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
