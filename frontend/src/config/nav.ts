import {
  BarChart3,
  Building2,
  LayoutDashboard,
  LifeBuoy,
  Settings,
  ShoppingBag,
  User,
  Users,
  type LucideIcon,
} from "lucide-react";

export type NavItem = {
  title: string;
  href: string;
  icon?: LucideIcon;
  /** Visible only to users having at least one of these roles (undefined = everyone). */
  roles?: string[];
  items?: { title: string; href: string }[];
};

export type NavGroup = {
  label: string;
  items: NavItem[];
};

export const siteConfig = {
  name: "نبیولا",
  description: "پنل مدیریت",
};

export const navGroups: NavGroup[] = [
  {
    label: "اصلی",
    items: [
      { title: "داشبورد", href: "/", icon: LayoutDashboard },
      {
        title: "تحلیل‌ها",
        href: "/analytics",
        icon: BarChart3,
        items: [
          { title: "نمای کلی", href: "/analytics/overview" },
          { title: "گزارش‌ها", href: "/analytics/reports" },
        ],
      },
    ],
  },
  {
    label: "مدیریت",
    items: [
      {
        title: "فروش",
        href: "/sales",
        icon: ShoppingBag,
        items: [
          { title: "سفارش‌ها", href: "/sales/orders" },
          { title: "محصولات", href: "/sales/products" },
        ],
      },
      { title: "کاربران", href: "/users", icon: Users, roles: ["Admin"] },
      { title: "سازمان‌ها", href: "/tenants", icon: Building2, roles: ["SuperAdmin"] },
      { title: "تیکت‌ها", href: "/tickets", icon: LifeBuoy },
    ],
  },
  {
    label: "سیستم",
    items: [
      { title: "پروفایل من", href: "/profile", icon: User },
      {
        title: "تنظیمات",
        href: "/settings",
        icon: Settings,
        items: [
          { title: "عمومی", href: "/settings/general" },
          { title: "امنیت", href: "/settings/security" },
        ],
      },
    ],
  },
];

/** Pages that exist but are not in the sidebar. */
export type NavRoute = {
  href: string;
  title: string;
  parent?: string;
  icon?: LucideIcon;
  roles?: string[];
};

const extraRoutes: NavRoute[] = [];

/** All concrete routes (except "/") that can be reached from the UI. */
export function getNavRoutes() {
  const routes: NavRoute[] = [];
  for (const group of navGroups) {
    for (const item of group.items) {
      if (item.items) {
        for (const sub of item.items) {
          routes.push({ href: sub.href, title: sub.title, parent: item.title, icon: item.icon, roles: item.roles });
        }
      } else if (item.href !== "/") {
        routes.push({ href: item.href, title: item.title, icon: item.icon, roles: item.roles });
      }
    }
  }
  return [...routes, ...extraRoutes];
}

/** True when the user holds at least one required role (or none is required). */
export function canAccess(userRoles: string[], required?: string[]) {
  return !required || required.length === 0 || required.some((r) => userRoles.includes(r));
}

export function getPageMeta(pathname: string) {
  if (pathname === "/") return { title: "داشبورد" };
  return getNavRoutes().find((r) => r.href === pathname) ?? { title: "داشبورد" };
}
