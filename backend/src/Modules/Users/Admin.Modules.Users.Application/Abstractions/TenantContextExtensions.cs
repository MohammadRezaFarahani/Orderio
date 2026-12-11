using Admin.BuildingBlocks.Application.Abstractions;
using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Domain.Tenants;

namespace Admin.Modules.Users.Application.Abstractions;

internal static class TenantContextExtensions
{
    public static Result<Guid> RequireTenant(this ITenantContext context) =>
        context.TenantId is { } id ? id : Result.Failure<Guid>(TenantErrors.Required);
}
