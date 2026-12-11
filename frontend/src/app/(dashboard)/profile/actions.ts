"use server";

import { cookies } from "next/headers";
import { redirect } from "next/navigation";
import { revalidatePath } from "next/cache";

import { problemToState, type FormState } from "@/lib/api/form-state";
import { changeMyPassword, updateMyProfile } from "@/lib/api/users";
import { PERSIST_COOKIE, REFRESH_COOKIE } from "@/lib/auth/constants";
import { authCookies, AUTH_COOKIE_NAMES } from "@/lib/auth/cookies";
import { refreshSession } from "@/lib/auth/refresh";
import { verifySession } from "@/lib/auth/session";

const text = (formData: FormData, key: string) => String(formData.get(key) ?? "").trim();

export async function updateProfileAction(_prev: FormState, formData: FormData): Promise<FormState> {
  await verifySession();

  const values = { firstName: text(formData, "firstName"), lastName: text(formData, "lastName") };
  const result = await updateMyProfile(values);
  if (!result.ok) return problemToState(result.problem, ["firstName", "lastName"], values);

  // The name lives inside the access token: renew it now so the sidebar updates immediately.
  const jar = await cookies();
  const refreshToken = jar.get(REFRESH_COOKIE)?.value;
  if (refreshToken) {
    const outcome = await refreshSession(refreshToken);
    if (outcome.status === "ok") {
      const persist = jar.get(PERSIST_COOKIE)?.value === "1";
      for (const [name, value, options] of authCookies(outcome.tokens, persist)) jar.set(name, value, options);
    }
  }

  revalidatePath("/profile");
  return { ok: true, message: "تغییرات ذخیره شد.", values };
}

export async function changePasswordAction(_prev: FormState, formData: FormData): Promise<FormState> {
  await verifySession();

  const currentPassword = String(formData.get("currentPassword") ?? "");
  const newPassword = String(formData.get("newPassword") ?? "");
  const confirmPassword = String(formData.get("confirmPassword") ?? "");

  if (newPassword !== confirmPassword) {
    return { ok: false, fieldErrors: { confirmPassword: "تکرار رمز عبور با رمز جدید یکسان نیست." } };
  }

  const result = await changeMyPassword({ currentPassword, newPassword });
  if (!result.ok) {
    // IncorrectPassword has no field in the validation list, so attach it to the right input.
    if (result.problem.code === "Users.IncorrectPassword") {
      return { ok: false, fieldErrors: { currentPassword: "رمز عبور فعلی اشتباه است." } };
    }
    return problemToState(result.problem, ["currentPassword", "newPassword"]);
  }

  // The backend revoked every session of this user: sign in again with the new password.
  const jar = await cookies();
  for (const name of AUTH_COOKIE_NAMES) jar.delete(name);
  redirect("/login?reason=password-changed");
}
