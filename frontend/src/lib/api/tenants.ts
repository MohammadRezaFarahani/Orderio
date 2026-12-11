import "server-only";

import { apiFetch } from "@/lib/api/client";
import type { TenantResponse } from "@/lib/api/types";

export const listTenants = () => apiFetch<TenantResponse[]>("/tenants");

export const createTenant = (body: {
  code: string;
  name: string;
  adminEmail: string;
  adminPassword: string;
  adminFirstName: string;
  adminLastName: string;
}) => apiFetch<TenantResponse>("/tenants", { method: "POST", body });
