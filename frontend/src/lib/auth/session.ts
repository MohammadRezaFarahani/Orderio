import "server-only";

import { cache } from "react";
import { cookies } from "next/headers";
import { redirect } from "next/navigation";

import { ACCESS_COOKIE, ROLES } from "@/lib/auth/constants";
import { decodeJwt, isFresh, rolesOf } from "@/lib/auth/jwt";
import type { Session } from "@/lib/auth/types";
import { initialsOf } from "@/lib/format";

/** The current session derived from the access-token cookie (null when signed out). Memoized per request. */
export const getSession = cache(async (): Promise<Session | null> => {
  const token = (await cookies()).get(ACCESS_COOKIE)?.value;
  if (!isFresh(token, 0)) return null;

  const claims = decodeJwt(token!);
  if (!claims) return null;

  const roles = rolesOf(claims);
  const firstName = claims.given_name ?? "";
  const lastName = claims.family_name ?? "";

  return {
    userId: claims.sub,
    tenantId: claims.tenant_id,
    email: claims.email ?? "",
    firstName,
    lastName,
    fullName: `${firstName} ${lastName}`.trim() || claims.email || "کاربر",
    initials: initialsOf(firstName, lastName),
    roles,
    isAdmin: roles.includes(ROLES.Admin),
    isSuperAdmin: roles.includes(ROLES.SuperAdmin),
  };
});

/**
 * Use at the top of every page, Server Action and data function that needs a user.
 * (A layout check alone is not enough: layouts don't re-run on client navigation.)
 */
export async function verifySession(): Promise<Session> {
  const session = await getSession();
  if (!session) redirect("/session-expired");
  return session;
}
