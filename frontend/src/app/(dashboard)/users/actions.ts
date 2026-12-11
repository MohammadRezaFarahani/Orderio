"use server";

import { revalidatePath } from "next/cache";

import { problemToState, type FormState } from "@/lib/api/form-state";
import { createUser, deleteUser, updateUser } from "@/lib/api/users";
import { verifySession } from "@/lib/auth/session";

const FIELDS = ["email", "password", "firstName", "lastName", "roles"] as const;

const forbidden: FormState = { ok: false, message: "شما اجازه‌ی انجام این عملیات را ندارید." };

const text = (formData: FormData, key: string) => String(formData.get(key) ?? "").trim();

// Server Actions are public HTTP endpoints: every one re-checks who is calling.
// (The backend enforces the same rules; this is the first line of defence and gives a clean UX.)

export async function createUserAction(_prev: FormState, formData: FormData): Promise<FormState> {
  const session = await verifySession();
  if (!session.isAdmin) return forbidden;

  const roles = formData.getAll("roles").map(String);
  const values = {
    email: text(formData, "email"),
    firstName: text(formData, "firstName"),
    lastName: text(formData, "lastName"),
    roles: roles.join(","),
  };

  const result = await createUser({
    email: values.email,
    password: String(formData.get("password") ?? ""),
    firstName: values.firstName,
    lastName: values.lastName,
    roles,
  });
  if (!result.ok) return problemToState(result.problem, FIELDS, values);

  revalidatePath("/users");
  return { ok: true };
}

export async function updateUserAction(_prev: FormState, formData: FormData): Promise<FormState> {
  const session = await verifySession();
  if (!session.isAdmin) return forbidden;

  const roles = formData.getAll("roles").map(String);
  const values = {
    firstName: text(formData, "firstName"),
    lastName: text(formData, "lastName"),
    isActive: formData.get("isActive") === "on" ? "on" : "",
    roles: roles.join(","),
  };

  const result = await updateUser(text(formData, "id"), {
    firstName: values.firstName,
    lastName: values.lastName,
    isActive: values.isActive === "on",
    roles,
  });
  if (!result.ok) return problemToState(result.problem, FIELDS, values);

  revalidatePath("/users");
  return { ok: true };
}

export async function deleteUserAction(_prev: FormState, formData: FormData): Promise<FormState> {
  const session = await verifySession();
  if (!session.isAdmin) return forbidden;

  const result = await deleteUser(text(formData, "id"));
  if (!result.ok) return problemToState(result.problem, []);

  revalidatePath("/users");
  return { ok: true };
}
