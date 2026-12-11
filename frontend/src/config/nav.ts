import {
  BarChart3,
  LayoutDashboard,
  LifeBuoy,
  Settings,
  ShoppingBag,
  Users,
  type LucideIcon,
} from "lucide-react";

export type NavItem = {
  title: string;
  href: string;
  icon?: LucideIcon;
  items?: { title: string; href: string }[];
};

export type NavGroup = {
  label: string;
  items: NavItem[];
};

export const siteConfig = {
  name: "نبیولا",
  description: "پنل مدیریت",
  user: { name: "محمد فراهانی", role: "مدیر کل", initials: "مف" },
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
      {
        title: "کاربران",
        href: "/users",
        icon: Users,
        items: [
          { title: "همه کاربران", href: "/users/all" },
          { title: "نقش‌ها", href: "/users/roles" },
        ],
      },
      { title: "تیکت‌ها", href: "/tickets", icon: LifeBuoy },
    ],
  },
  {
    label: "سیستم",
    items: [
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

/** All concrete routes (except "/") that appear in the sidebar. */
export function getNavRoutes() {
  const routes: { href: string; title: string; parent?: string; icon?: LucideIcon }[] = [];
  for (const group of navGroups) {
    for (const item of group.items) {
      if (item.items) {
        for (const sub of item.items) {
          routes.push({ href: sub.href, title: sub.title, parent: item.title, icon: item.icon });
        }
      } else if (item.href !== "/") {
        routes.push({ href: item.href, title: item.title, icon: item.icon });
      }
    }
  }
  return routes;
}

export function getPageMeta(pathname: string) {
  if (pathname === "/") return { title: "داشبورد" };
  return getNavRoutes().find((r) => r.href === pathname) ?? { title: "داشبورد" };
}
