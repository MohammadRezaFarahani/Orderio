export const faNumber = new Intl.NumberFormat("fa-IR");

/** Solar Hijri date (fa-IR default calendar), optionally with time. */
export function formatDate(iso: string | null | undefined, withTime = false): string {
  if (!iso) return "—";
  return new Intl.DateTimeFormat("fa-IR", {
    dateStyle: "medium",
    ...(withTime ? { timeStyle: "short" } : {}),
  }).format(new Date(iso));
}

export const roleLabels: Record<string, string> = {
  SuperAdmin: "مدیر کل پلتفرم",
  Admin: "مدیر سازمان",
  User: "کاربر",
};

export const roleLabel = (role: string) => roleLabels[role] ?? role;

/** Highest role first. */
export function primaryRole(roles: string[]): string {
  return ["SuperAdmin", "Admin", "User"].find((r) => roles.includes(r)) ?? "User";
}

export function initialsOf(firstName: string, lastName: string): string {
  const a = firstName.trim().charAt(0);
  const b = lastName.trim().charAt(0);
  return (a + b).trim() || "؟";
}
