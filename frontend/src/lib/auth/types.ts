/** Serializable view of the signed-in user (safe to pass to Client Components). */
export type Session = {
  userId: string;
  tenantId: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  initials: string;
  roles: string[];
  isAdmin: boolean;
  isSuperAdmin: boolean;
};

export type Tokens = {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
};
