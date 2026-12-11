using Admin.BuildingBlocks.Domain;

namespace Admin.Modules.Users.Domain.Tenants;

public static class TenantErrors
{
    public static readonly Error Required = Error.Validation("Tenants.Required", "A tenant is required. Send the 'X-Tenant' header.");

    public static readonly Error NotFound = Error.NotFound("Tenants.NotFound", "The tenant was not found or is inactive.");

    public static readonly Error CodeAlreadyExists = Error.Conflict("Tenants.CodeAlreadyExists", "A tenant with this code already exists.");
}
