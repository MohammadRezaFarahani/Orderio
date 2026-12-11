"use server";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";

import { apiFetch } from "@/lib/api/client";
import { problemToState, type FormState } from "@/lib/api/form-state";
import type { AuthResponse } from "@/lib/api/types";
import { authCookies, AUTH_COOKIE_NAMES } from "@/lib/auth/cookies";
import { REFRESH_COOKIE, TENANT_COOKIE } from "@/lib/auth/constants";

const LOGIN_FIELDS = ["tenant", "email", "password"] as const;

/** Only same-site absolute paths; never "//host" or "/\host" (open redirect). */
function safeNext(value: FormDataEntryValue | null): string {
  const next = typeof value === "string" ? value : "";
  if (!next.startsWith("/") || next.startsWith("//") || next.startsWith("/\\")) return "/";
  if (next === "/login" || next.startsWith("/login?") || next.startsWith("/session-expired")) return "/";
  return next;
}

export async function login(_prev: FormState, formData: FormData): Promise<FormState> {
  const tenant = String(formData.get("tenant") ?? "").trim().toLowerCase();
  const email = String(formData.get("email") ?? "").trim();
  const password = String(formData.get("password") ?? "");
  const remember = formData.get("remember") === "on";
  const values = { tenant, email };

  const fieldErrors: Record<string, string> = {};
  if (!tenant) fieldErrors.tenant = "کد سازمان را وارد کنید.";
  if (!email) fieldErrors.email = "ایمیل را وارد کنید.";
  else if (!/^\S+@\S+\.\S+$/.test(email)) fieldErrors.email = "ایمیل معتبر وارد کنید.";
  if (!password) fieldErrors.password = "رمز عبور را وارد کنید.";
  if (Object.keys(fieldErrors).length > 0) return { ok: false, fieldErrors, values };

  const result = await apiFetch<AuthResponse>("/auth/login", {
    method: "POST",
    body: { email, password },
    auth: false,
    tenant,
  });
  if (!result.ok) return problemToState(result.problem, LOGIN_FIELDS, values);

  const jar = await cookies();
  for (const [name, value, options] of authCookies(result.data, remember)) jar.set(name, value, options);
  jar.set(TENANT_COOKIE, tenant, {
    httpOnly: true,
    sameSite: "lax",
    secure: process.env.NODE_ENV === "production",
    path: "/",
    maxAge: 60 * 60 * 24 * 365,
  });

  redirect(safeNext(formData.get("next")));
}

export async function logout(): Promise<void> {
  const jar = await cookies();
  const refreshToken = jar.get(REFRESH_COOKIE)?.value;

  // Best effort: revoke the refresh token server-side; the local session ends either way.
  if (refreshToken) {
    await apiFetch<void>("/auth/logout", { method: "POST", body: { refreshToken }, auth: false });
  }

  for (const name of AUTH_COOKIE_NAMES) jar.delete(name);
  redirect("/login");
}
