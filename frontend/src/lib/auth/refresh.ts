import { API_BASE } from "@/lib/api/config";
import type { Tokens } from "@/lib/auth/types";

export type RefreshOutcome =
  | { status: "ok"; tokens: Tokens }
  /** The refresh token is unknown/expired/revoked: the user must sign in again. */
  | { status: "invalid" }
  /** Backend unreachable or throttled: keep the session, try again later. */
  | { status: "unavailable" };

// Refresh tokens are single-use (rotation), and the backend revokes the whole session family if an old
// one is replayed. A page load fires several requests at once (RSC, prefetches, actions) that all
// notice the expired access token, so refreshes for the same token must be shared:
//  - in-flight requests are coalesced,
//  - for a short window late requests that still carry the OLD cookie get the SAME result.
const inflight = new Map<string, Promise<RefreshOutcome>>();
const recent = new Map<string, { outcome: RefreshOutcome; at: number }>();
const REUSE_WINDOW_MS = 30_000;

export function refreshSession(refreshToken: string, clientIp?: string): Promise<RefreshOutcome> {
  const cached = recent.get(refreshToken);
  if (cached && Date.now() - cached.at < REUSE_WINDOW_MS) return Promise.resolve(cached.outcome);

  let pending = inflight.get(refreshToken);
  if (!pending) {
    pending = callBackend(refreshToken, clientIp)
      .then((outcome) => {
        if (outcome.status !== "unavailable") remember(refreshToken, outcome);
        return outcome;
      })
      .finally(() => inflight.delete(refreshToken));
    inflight.set(refreshToken, pending);
  }
  return pending;
}

function remember(token: string, outcome: RefreshOutcome) {
  const now = Date.now();
  for (const [key, entry] of recent) {
    if (now - entry.at > REUSE_WINDOW_MS) recent.delete(key);
  }
  recent.set(token, { outcome, at: now });
}

async function callBackend(refreshToken: string, clientIp?: string): Promise<RefreshOutcome> {
  try {
    const res = await fetch(`${API_BASE}/auth/refresh`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        ...(clientIp ? { "X-Forwarded-For": clientIp } : {}),
      },
      body: JSON.stringify({ refreshToken }),
      cache: "no-store",
      signal: AbortSignal.timeout(10_000),
    });

    if (res.ok) return { status: "ok", tokens: (await res.json()) as Tokens };
    if (res.status === 400 || res.status === 401 || res.status === 403) return { status: "invalid" };
    return { status: "unavailable" };
  } catch {
    return { status: "unavailable" };
  }
}
