using Admin.BuildingBlocks.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Admin.BuildingBlocks.Presentation;

/// <summary>
/// Determines the tenant of the request. Must run after authentication.
/// Authenticated requests use the <c>tenant_id</c> claim of the token (a client cannot override it);
/// anonymous requests (login/register) select the tenant with the <c>X-Tenant</c> header.
/// </summary>
public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Tenant";

    public async Task InvokeAsync(HttpContext context, ITenantContextSetter setter, ITenantResolver resolver)
    {
        var tenantClaim = context.User.FindFirst(AppClaims.TenantId)?.Value;

        if (context.User.Identity?.IsAuthenticated == true && Guid.TryParse(tenantClaim, out var claimTenantId))
        {
            setter.Set(claimTenantId);
        }
        else if (context.Request.Headers.TryGetValue(HeaderName, out var header) && !string.IsNullOrWhiteSpace(header))
        {
            var tenantId = await resolver.ResolveByCodeAsync(header.ToString(), context.RequestAborted);
            if (tenantId is null)
            {
                await Results.Problem(
                    title: "Not found",
                    detail: "The tenant was not found or is inactive.",
                    statusCode: StatusCodes.Status404NotFound,
                    extensions: new Dictionary<string, object?> { ["code"] = "Tenants.NotFound" })
                    .ExecuteAsync(context);
                return;
            }

            setter.Set(tenantId.Value);
        }

        await next(context);
    }
}
