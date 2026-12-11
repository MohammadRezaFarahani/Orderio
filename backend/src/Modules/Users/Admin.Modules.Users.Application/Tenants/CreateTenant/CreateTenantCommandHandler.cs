using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain;
using Admin.Modules.Users.Domain.Tenants;
using Admin.Modules.Users.Domain.Users;

namespace Admin.Modules.Users.Application.Tenants;

internal sealed class CreateTenantCommandHandler(
    ITenantRepository tenants,
    IIdentityService identity,
    ITenantContextSetter tenantSetter,
    TimeProvider timeProvider) : ICommandHandler<CreateTenantCommand, TenantResponse>
{
    public async Task<Result<TenantResponse>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToLowerInvariant();
        if (await tenants.ExistsByCodeAsync(code, cancellationToken))
        {
            return Result.Failure<TenantResponse>(TenantErrors.CodeAlreadyExists);
        }

        var now = timeProvider.GetUtcNow();
        var tenant = Tenant.Create(code, request.Name, now);
        tenants.Add(tenant);

        // Everything below happens "inside" the new tenant. The tenant and its first admin are
        // persisted together by the identity service's SaveChanges (nothing is saved if it fails).
        tenantSetter.Set(tenant.Id);
        var admin = User.Create(tenant.Id, request.AdminEmail.Trim(), request.AdminFirstName, request.AdminLastName, now);
        var created = await identity.CreateAsync(admin, request.AdminPassword, [Roles.Admin], cancellationToken);

        return created.IsFailure
            ? Result.Failure<TenantResponse>(created.Error)
            : new TenantResponse(tenant.Id, tenant.Code, tenant.Name, tenant.IsActive, tenant.CreatedAt);
    }
}
