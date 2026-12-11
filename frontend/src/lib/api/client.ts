import "server-only";

import { cookies, headers } from "next/headers";
import { redirect } from "next/navigation";

import { API_BASE } from "@/lib/api/config";
import type { ApiProblem, ApiResult } from "@/lib/api/types";
import { ACCESS_COOKIE } from "@/lib/auth/constants";

type Options = {
  method?: "GET" | "POST" | "PUT" | "DELETE";
  body?: unknown;
  /** Send the access token (default). Use `false` for login/logout. */
  auth?: boolean;
  /** Tenant code for anonymous calls (login/register). */
  tenant?: string;
};

/**
 * The only place that talks to the backend. Runs on the server, so tokens never reach the browser.
 * - attaches the access token from the httpOnly cookie,
 * - forwards the caller's IP (the backend rate-limits per client IP, not per Next.js server),
 * - turns failures into a typed `ApiResult` instead of throwing,
 * - sends the user to /session-expired when the backend rejects the token (401).
 */
export async function apiFetch<T>(path: string, options: Options = {}): Promise<ApiResult<T>> {
  const { method = "GET", body, auth = true, tenant } = options;

  const requestHeaders: Record<string, string> = { Accept: "application/json" };
  if (body !== undefined) requestHeaders["Content-Type"] = "application/json";
  if (tenant) requestHeaders["X-Tenant"] = tenant;

  const forwardedFor = (await headers()).get("x-forwarded-for")?.split(",").at(-1)?.trim();
  if (forwardedFor) requestHeaders["X-Forwarded-For"] = forwardedFor;

  if (auth) {
    const token = (await cookies()).get(ACCESS_COOKIE)?.value;
    if (!token) redirect("/session-expired");
    requestHeaders.Authorization = `Bearer ${token}`;
  }

  let response: Response;
  try {
    response = await fetch(`${API_BASE}${path}`, {
      method,
      headers: requestHeaders,
      body: body !== undefined ? JSON.stringify(body) : undefined,
      cache: "no-store",
      signal: AbortSignal.timeout(15_000),
    });
  } catch {
    return { ok: false, problem: { status: 0, title: "Backend unreachable" } };
  }

  if (response.ok) {
    return { ok: true, data: (response.status === 204 ? undefined : await response.json()) as T };
  }

  if (response.status === 401 && auth) redirect("/session-expired");

  return { ok: false, problem: await readProblem(response) };
}

async function readProblem(response: Response): Promise<ApiProblem> {
  try {
    const p = await response.json();
    return {
      status: response.status,
      title: p.title ?? response.statusText,
      detail: p.detail,
      code: p.code,
      errors: Array.isArray(p.errors) ? p.errors : undefined,
    };
  } catch {
    return { status: response.status, title: response.statusText };
  }
}
