export const ACCESS_COOKIE = "access_token";
export const REFRESH_COOKIE = "refresh_token";
/** "1" when the user ticked "remember me" (refresh cookie persists across browser restarts). */
export const PERSIST_COOKIE = "auth_persist";
/** Last tenant code used to sign in (pre-fills the login form). */
export const TENANT_COOKIE = "tenant";

/** Routes reachable without a session. */
export const PUBLIC_PATHS = ["/login", "/session-expired"];

export const ROLES = {
  SuperAdmin: "SuperAdmin",
  Admin: "Admin",
  User: "User",
} as const;
export const ASSIGNABLE_ROLES = ["Admin", "User"] as const;
