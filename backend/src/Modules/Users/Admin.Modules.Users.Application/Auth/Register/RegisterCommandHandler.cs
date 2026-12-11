using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class RegisterCommandHandler(
    IUserRepository users,
    IIdentityService identity,
    ITenantContext tenant,
    TimeProvider timeProvider) : ICommandHandler<RegisterCommand, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenant.RequireTenant();
        if (tenantId.IsFailure)
        {
            return Result.Failure<UserResponse>(tenantId.Error);
        }

        var email = request.Email.Trim();
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
        {
            return Result.Failure<UserResponse>(UserErrors.EmailAlreadyExists);
        }

        var user = User.Create(tenantId.Value, email, request.FirstName, request.LastName, timeProvider.GetUtcNow());
        var result = await identity.CreateAsync(user, request.Password, [Roles.User], cancellationToken);

        return result.IsFailure
            ? Result.Failure<UserResponse>(result.Error)
            : user.ToResponse([Roles.User]);
    }
}
