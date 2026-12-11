import "server-only";

import { apiFetch } from "@/lib/api/client";
import type { PagedList, UserResponse } from "@/lib/api/types";

export function listUsers(params: { search?: string; page?: number; pageSize?: number }) {
  const query = new URLSearchParams();
  if (params.search) query.set("search", params.search);
  query.set("page", String(params.page ?? 1));
  query.set("pageSize", String(params.pageSize ?? 10));
  return apiFetch<PagedList<UserResponse>>(`/users?${query}`);
}

export const getMe = () => apiFetch<UserResponse>("/users/me");

export const createUser = (body: {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  roles: string[];
}) => apiFetch<UserResponse>("/users", { method: "POST", body });

export const updateUser = (
  id: string,
  body: { firstName: string; lastName: string; isActive: boolean; roles: string[] },
) => apiFetch<UserResponse>(`/users/${id}`, { method: "PUT", body });

export const deleteUser = (id: string) => apiFetch<void>(`/users/${id}`, { method: "DELETE" });

export const updateMyProfile = (body: { firstName: string; lastName: string }) =>
  apiFetch<void>("/users/me", { method: "PUT", body });

export const changeMyPassword = (body: { currentPassword: string; newPassword: string }) =>
  apiFetch<void>("/users/me/change-password", { method: "POST", body });
