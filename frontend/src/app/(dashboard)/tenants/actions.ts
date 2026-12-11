"use server";

import { revalidatePath } from "next/cache";

import { problemToState, type FormState } from "@/lib/api/form-state";
import { createTenant } from "@/lib/api/tenants";
import { verifySession } from "@/lib/auth/session";

const FIELDS = ["code", "name", "adminEmail", "adminPassword", "adminFirstName", "adminLastName"] as const;
const text = (formData: FormData, key: string) => String(formData.get(key) ?? "").trim();

export async function createTenantAction(_prev: FormState, formData: FormData): Promise<FormState> {
  const session = await verifySession();
  if (!session.isSuperAdmin) return { ok: false, message: "شما اجازه‌ی انجام این عملیات را ندارید." };

  const values = {
    code: text(formData, "code").toLowerCase(),
    name: text(formData, "name"),
    adminEmail: text(formData, "adminEmail"),
    adminFirstName: text(formData, "adminFirstName"),
    adminLastName: text(formData, "adminLastName"),
  };

  const result = await createTenant({ ...values, adminPassword: String(formData.get("adminPassword") ?? "") });
  if (!result.ok) return problemToState(result.problem, FIELDS, values);

  revalidatePath("/tenants");
  return { ok: true };
}
