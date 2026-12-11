import {
  ACCESS_COOKIE,
  PERSIST_COOKIE,
  REFRESH_COOKIE,
} from "@/lib/auth/constants";
import type { Tokens } from "@/lib/auth/types";

export type CookieOptions = {
  httpOnly: boolean;
  secure: boolean;
  sameSite: "lax";
  path: string;
  expires?: Date;
  maxAge?: number;
};

const base: CookieOptions = {
  httpOnly: true, // not readable from browser JavaScript (XSS can't steal the tokens)
  secure: process.env.NODE_ENV === "production",
  sameSite: "lax",
  path: "/",
};

/**
 * Cookies that represent a signed-in session, as [name, value, options] tuples.
 * Returned as data so the same logic works for `cookies()` (Server Actions),
 * `NextResponse.cookies` (proxy) and route handlers.
 */
export function authCookies(tokens: Tokens, persist: boolean): [string, string, CookieOptions][] {
  return [
    [ACCESS_COOKIE, tokens.accessToken, { ...base, expires: new Date(tokens.accessTokenExpiresAt) }],
    [
      REFRESH_COOKIE,
      tokens.refreshToken,
      // without "remember me" the refresh token is a session cookie (gone when the browser closes)
      persist ? { ...base, expires: new Date(tokens.refreshTokenExpiresAt) } : { ...base },
    ],
    [PERSIST_COOKIE, persist ? "1" : "0", persist ? { ...base, expires: new Date(tokens.refreshTokenExpiresAt) } : { ...base }],
  ];
}

export const AUTH_COOKIE_NAMES = [ACCESS_COOKIE, REFRESH_COOKIE, PERSIST_COOKIE];
