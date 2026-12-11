import { NextResponse, type NextRequest } from "next/server";

import { PUBLIC_PATHS, ACCESS_COOKIE, PERSIST_COOKIE, REFRESH_COOKIE } from "@/lib/auth/constants";
import { authCookies, AUTH_COOKIE_NAMES } from "@/lib/auth/cookies";
import { isFresh } from "@/lib/auth/jwt";
import { refreshSession } from "@/lib/auth/refresh";
import type { Tokens } from "@/lib/auth/types";

/**
 * Optimistic auth gate (cookies only, no per-request backend call) + silent token renewal.
 *  - no valid session           -> /login
 *  - expired access token       -> exchange the refresh token, then continue with the new cookies
 *  - signed in and opening /login -> /
 * Real authorization still happens in the Server Actions/pages (verifySession) and in the backend.
 */
export async function proxy(request: NextRequest) {
  const { pathname, search } = request.nextUrl;
  const isPublic = PUBLIC_PATHS.includes(pathname);

  let access = request.cookies.get(ACCESS_COOKIE)?.value;
  const refresh = request.cookies.get(REFRESH_COOKIE)?.value;
  const persist = request.cookies.get(PERSIST_COOKIE)?.value === "1";

  let renewed: Tokens | null = null;
  let sessionRevoked = false;

  if (!isFresh(access) && refresh && pathname !== "/session-expired") {
    const clientIp = request.headers.get("x-forwarded-for")?.split(",").at(-1)?.trim();
    const outcome = await refreshSession(refresh, clientIp);

    if (outcome.status === "ok") {
      renewed = outcome.tokens;
      access = renewed.accessToken;
      // make the new tokens visible to the Server Components/Actions of THIS request
      request.cookies.set(ACCESS_COOKIE, renewed.accessToken);
      request.cookies.set(REFRESH_COOKIE, renewed.refreshToken);
    } else if (outcome.status === "invalid") {
      sessionRevoked = true;
    }
  }

  const signedIn = isFresh(access);

  if (!signedIn && !isPublic) {
    const loginUrl = new URL("/login", request.url);
    if (pathname !== "/") loginUrl.searchParams.set("next", pathname + search);
    const redirect = NextResponse.redirect(loginUrl);
    if (sessionRevoked) for (const name of AUTH_COOKIE_NAMES) redirect.cookies.delete(name);
    return redirect;
  }

  if (signedIn && pathname === "/login") {
    return NextResponse.redirect(new URL("/", request.url));
  }

  const response = NextResponse.next({ request });
  if (renewed) {
    for (const [name, value, options] of authCookies(renewed, persist)) response.cookies.set(name, value, options);
  }
  return response;
}

export const config = {
  // everything except Next internals and static files
  matcher: ["/((?!_next/static|_next/image|favicon\\.ico|.*\\.(?:svg|png|jpg|jpeg|gif|webp|ico|css|js|map|woff2?)$).*)"],
};
