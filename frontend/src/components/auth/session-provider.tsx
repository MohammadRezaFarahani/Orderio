"use client";

import * as React from "react";

import type { Session } from "@/lib/auth/types";

const SessionContext = React.createContext<Session | null>(null);

/** Gives Client Components (nav, command palette) the signed-in user. Authorization is still enforced on the server. */
export function SessionProvider({ session, children }: { session: Session; children: React.ReactNode }) {
  return <SessionContext value={session}>{children}</SessionContext>;
}

export function useSession(): Session {
  const session = React.useContext(SessionContext);
  if (!session) throw new Error("useSession must be used inside <SessionProvider>.");
  return session;
}
