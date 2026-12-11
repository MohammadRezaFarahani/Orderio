// Mirrors the DTOs of the backend (see /openapi/v1.json).

export type UserResponse = {
  tenantId: string;
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  isActive: boolean;
  roles: string[];
  createdAt: string;
  lastLoginAt: string | null;
};

export type PagedList<T> = {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
};

export type TenantResponse = {
  id: string;
  code: string;
  name: string;
  isActive: boolean;
  createdAt: string;
};

export type AuthResponse = {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
};

/** RFC 9457 problem details as returned by the backend. */
export type ApiProblem = {
  /** HTTP status; 0 means the backend could not be reached. */
  status: number;
  title: string;
  detail?: string;
  /** Stable machine-readable error code, e.g. "Users.EmailAlreadyExists". */
  code?: string;
  /** Present for validation errors: `code` is the field name (PascalCase). */
  errors?: { code: string; description: string }[];
};

export type ApiResult<T> = { ok: true; data: T } | { ok: false; problem: ApiProblem };
