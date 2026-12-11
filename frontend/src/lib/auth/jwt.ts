export type TokenClaims = {
  sub: string;
  tenant_id: string;
  email?: string;
  given_name?: string;
  family_name?: string;
  role?: string | string[];
  exp: number;
};

/**
 * Reads the payload of a JWT WITHOUT verifying the signature.
 * That is fine here: it is only used for UI decisions and optimistic checks;
 * the backend verifies every token on every API call.
 */
export function decodeJwt(token: string): TokenClaims | null {
  const payload = token.split(".")[1];
  if (!payload) return null;
  try {
    const claims = JSON.parse(Buffer.from(payload, "base64url").toString("utf8"));
    return typeof claims?.exp === "number" && typeof claims?.sub === "string" ? claims : null;
  } catch {
    return null;
  }
}

/** True when the token exists and is valid for at least `skewSeconds` more seconds. */
export function isFresh(token: string | undefined, skewSeconds = 15): boolean {
  if (!token) return false;
  const claims = decodeJwt(token);
  return !!claims && claims.exp * 1000 > Date.now() + skewSeconds * 1000;
}

export function rolesOf(claims: TokenClaims): string[] {
  if (!claims.role) return [];
  return Array.isArray(claims.role) ? claims.role : [claims.role];
}
