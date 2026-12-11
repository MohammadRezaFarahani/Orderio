using Admin.BuildingBlocks.Application.Messaging;
using Admin.BuildingBlocks.Presentation;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Application.Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Admin.Modules.Users.Presentation;

internal sealed class AuthEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("auth")
            .WithTags("Auth")
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.Auth)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        group.MapPost("register", async (RegisterCommand command, ISender sender, CancellationToken ct) =>
                ApiResults.Created(await sender.Send(command, ct), user => $"/api/v1/users/{user.Id}"))
            .WithSummary("ثبت‌نام کاربر جدید")
            .WithDescription("کاربر با نقش `User` در tenant مشخص‌شده با هدر `X-Tenant` ساخته می‌شود. ایمیل در هر tenant یکتاست.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("login", async (LoginCommand command, ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(command, ct)))
            .WithSummary("ورود")
            .WithDescription("هدر `X-Tenant` الزامی است. بعد از ۵ ورود ناموفق، حساب ۱۵ دقیقه قفل می‌شود (`403`).")
            .Produces<AuthResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("refresh", async (RefreshTokenCommand command, ISender sender, CancellationToken ct) =>
                ApiResults.Ok(await sender.Send(command, ct)))
            .WithSummary("نوسازی توکن")
            .WithDescription("refresh token قدیمی باطل می‌شود و یک جفت توکن جدید برمی‌گردد. استفاده‌ی دوباره از یک refresh token باطل‌شده، همه‌ی نشست‌های آن کاربر را باطل می‌کند.")
            .Produces<AuthResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapPost("logout", async (LogoutCommand command, ISender sender, CancellationToken ct) =>
                ApiResults.NoContent(await sender.Send(command, ct)))
            .WithSummary("خروج")
            .WithDescription("refresh token را باطل می‌کند. تکراری یا ناشناس بودن توکن خطا نمی‌دهد.")
            .Produces(StatusCodes.Status204NoContent);
    }
}
