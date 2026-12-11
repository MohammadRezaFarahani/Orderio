using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Presentation;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Application.Tenants;
using Admin.Modules.Users.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Admin.Modules.Users.Presentation;

internal sealed class TenantsEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("tenants")
            .WithTags("Tenants")
            .RequireAuthorization(p => p.RequireRole(Roles.SuperAdmin))
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapGet(string.Empty, async (ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(new GetTenantsQuery(), ct)))
            .WithSummary("لیست همه‌ی tenant ها")
            .Produces<IReadOnlyList<TenantResponse>>();

        group.MapPost(string.Empty, async (CreateTenantCommand command, ISender sender, CancellationToken ct) =>
                ApiResults.Created(await sender.Send(command, ct), tenant => $"/api/v1/tenants/{tenant.Id}"))
            .WithSummary("ساخت tenant همراه با اولین مدیر آن")
            .WithDescription("tenant و کاربر Admin اولیه‌ی آن با هم ساخته می‌شوند (اگر ساخت مدیر شکست بخورد، چیزی ذخیره نمی‌شود). کد tenant: حروف کوچک انگلیسی، عدد و خط تیره؛ کد `system` رزرو است.")
            .Produces<TenantResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
