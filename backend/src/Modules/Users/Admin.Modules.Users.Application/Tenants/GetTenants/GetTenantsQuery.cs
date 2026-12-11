using Admin.BuildingBlocks.Application.Messaging;
using Admin.Modules.Users.Application.Abstractions;

namespace Admin.Modules.Users.Application.Tenants;

public sealed record GetTenantsQuery : IQuery<IReadOnlyList<TenantResponse>>;
