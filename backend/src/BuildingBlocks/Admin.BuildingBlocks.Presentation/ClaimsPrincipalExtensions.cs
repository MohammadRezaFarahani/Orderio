using System.Security.Claims;
using Admin.BuildingBlocks.Application.Abstractions;

namespace Admin.BuildingBlocks.Presentation;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst(AppClaims.UserId)?.Value, out var id)
            ? id
            : throw new InvalidOperationException("The authenticated principal has no valid user id claim.");
}
