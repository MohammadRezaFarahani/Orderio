using System.Security.Claims;
using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Application.Models;
using Admin.BuildingBlocks.Presentation;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Application.Users;
using Admin.Modules.Users.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Admin.Modules.Users.Presentation;

internal sealed class UsersEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("users")
            .WithTags("Users")
            .RequireAuthorization()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        // ---- current user ----
        users.MapGet("me", async (ClaimsPrincipal principal, ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(new GetCurrentUserQuery(principal.GetUserId()), ct)))
            .WithSummary("پروفایل کاربر جاری")
            .Produces<UserResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        users.MapPut("me", async (UpdateProfileRequest body, ClaimsPrincipal principal, ISender sender, CancellationToken ct) =>
                ApiResults.NoContent(await sender.Send(new UpdateProfileCommand(principal.GetUserId(), body.FirstName, body.LastName), ct)))
            .WithSummary("ویرایش نام و نام خانوادگی کاربر جاری")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        users.MapPost("me/change-password", async (ChangePasswordRequest body, ClaimsPrincipal principal, ISender sender, CancellationToken ct) =>
                ApiResults.NoContent(await sender.Send(new ChangePasswordCommand(principal.GetUserId(), body.CurrentPassword, body.NewPassword), ct)))
            .WithSummary("تغییر رمز عبور")
            .WithDescription("بعد از تغییر موفق، کاربر از همه‌ی نشست‌ها خارج می‌شود (همه‌ی refresh token ها باطل می‌شوند).")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        // ---- tenant administration (Admin of the current tenant) ----
        var admin = users.MapGroup(string.Empty)
            .RequireAuthorization(p => p.RequireRole(Roles.Admin))
            .ProducesProblem(StatusCodes.Status403Forbidden);

        admin.MapGet(string.Empty, async (string? search, int? page, int? pageSize, ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(new GetUsersQuery(search, page ?? 1, pageSize ?? 20), ct)))
            .WithSummary("لیست کاربران tenant جاری")
            .WithDescription("صفحه‌بندی‌شده (`page` از ۱، `pageSize` بین ۱ تا ۱۰۰). `search` روی ایمیل، نام و نام خانوادگی جست‌وجو می‌کند.")
            .Produces<PagedList<UserResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        admin.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(new GetUserByIdQuery(id), ct)))
            .WithSummary("جزئیات یک کاربر")
            .WithDescription("کاربر tenant دیگر `404` برمی‌گرداند.")
            .Produces<UserResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        admin.MapPost(string.Empty, async (CreateUserCommand command, ISender sender, CancellationToken ct) =>
                ApiResults.Created(await sender.Send(command, ct), user => $"/api/v1/users/{user.Id}"))
            .WithSummary("ساخت کاربر")
            .WithDescription("نقش‌های قابل تخصیص: `Admin` و `User`.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        admin.MapPut("{id:guid}", async (Guid id, UpdateUserRequest body, ClaimsPrincipal principal, ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(
                    new UpdateUserCommand(principal.GetUserId(), id, body.FirstName, body.LastName, body.IsActive, body.Roles), ct)))
            .WithSummary("ویرایش کاربر (نام، فعال/غیرفعال، نقش‌ها)")
            .WithDescription("غیرفعال کردن کاربر همه‌ی نشست‌هایش را باطل می‌کند. ادمین نمی‌تواند خودش را غیرفعال یا از نقش Admin خارج کند (`403`).")
            .Produces<UserResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        admin.MapDelete("{id:guid}", async (Guid id, ClaimsPrincipal principal, ISender sender, CancellationToken ct) =>
                ApiResults.NoContent(await sender.Send(new DeleteUserCommand(principal.GetUserId(), id), ct)))
            .WithSummary("حذف کاربر")
            .WithDescription("ادمین نمی‌تواند خودش را حذف کند (`403`).")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private sealed record UpdateProfileRequest(string FirstName, string LastName);

    private sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

    private sealed record UpdateUserRequest(string FirstName, string LastName, bool IsActive, IReadOnlyCollection<string> Roles);
}
