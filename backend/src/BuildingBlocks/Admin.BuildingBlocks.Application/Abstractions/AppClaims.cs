namespace Admin.BuildingBlocks.Application.Abstractions;

/// <summary>Claim names used in access tokens (kept raw, no WS-Federation URI mapping).</summary>
public static class AppClaims
{
    public const string UserId = "sub";
    public const string TenantId = "tenant_id";
    public const string Role = "role";
}
