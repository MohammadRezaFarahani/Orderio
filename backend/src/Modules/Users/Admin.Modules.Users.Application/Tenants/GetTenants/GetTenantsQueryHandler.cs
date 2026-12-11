using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Tenants;

internal sealed class GetTenantsQueryHandler(ITenantRepository tenants) : IQueryHandler<GetTenantsQuery, IReadOnlyList<TenantResponse>>
{
    public async Task<Result<IReadOnlyList<TenantResponse>>> Handle(GetTenantsQuery request, CancellationToken cancellationToken) =>
        Result.Success(await tenants.ListAsync(cancellationToken));
}
