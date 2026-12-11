namespace Admin.BuildingBlocks.Presentation;

public static class RateLimitPolicies
{
    /// <summary>Strict per-IP limit for anonymous auth endpoints (login/register/refresh).</summary>
    public const string Auth = "auth";
}
