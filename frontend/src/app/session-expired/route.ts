import { NextResponse, type NextRequest } from "next/server";

import { AUTH_COOKIE_NAMES } from "@/lib/auth/cookies";

/**
 * Landing point when the backend rejects a token. Cookies can't be modified while rendering a page,
 * so this route handler clears the session and sends the user to the login form.
 */
export function GET(request: NextRequest) {
  const response = NextResponse.redirect(new URL("/login?reason=expired", request.url));
  for (const name of AUTH_COOKIE_NAMES) response.cookies.delete(name);
  return response;
}
