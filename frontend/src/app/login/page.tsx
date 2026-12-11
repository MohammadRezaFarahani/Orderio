import type { Metadata } from "next";
import { cookies } from "next/headers";
import { BarChart3, ShieldCheck, Zap } from "lucide-react";

import { LoginForm } from "@/components/auth/login-form";
import { ThemeToggle } from "@/components/theme-toggle";
import { siteConfig } from "@/config/nav";
import { TENANT_COOKIE } from "@/lib/auth/constants";

export const metadata: Metadata = { title: "ورود | نبیولا" };

const features = [
  { icon: BarChart3, title: "گزارش‌های لحظه‌ای", text: "فروش، کاربران و سفارش‌ها را یک‌جا ببینید." },
  { icon: Zap, title: "سریع و سبک", text: "رابطی روان که برای کار روزانه ساخته شده است." },
  { icon: ShieldCheck, title: "امن و قابل اعتماد", text: "کنترل دسترسی بر اساس نقش‌ها." },
];

const notices: Record<string, string> = {
  expired: "نشست شما منقضی شده است. لطفاً دوباره وارد شوید.",
  "password-changed": "رمز عبور تغییر کرد. با رمز جدید وارد شوید.",
};

export default async function LoginPage({
  searchParams,
}: {
  searchParams: Promise<{ next?: string; reason?: string }>;
}) {
  const { next, reason } = await searchParams;
  const lastTenant = (await cookies()).get(TENANT_COOKIE)?.value;
  const defaultTenant = lastTenant ?? process.env.DEFAULT_TENANT ?? "";

  return (
    <div className="grid min-h-dvh lg:grid-cols-2">
      {/* form side */}
      <main className="relative flex flex-col px-6 py-8 sm:px-12">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-3">
            <div className="grid size-9 place-items-center rounded-[10px] bg-primary text-[22px] leading-none font-black text-primary-foreground">
              <span className="-mt-1">ن</span>
            </div>
            <span className="text-[17px] font-extrabold">{siteConfig.name}</span>
          </div>
          <ThemeToggle />
        </div>

        <div className="mx-auto flex w-full max-w-sm flex-1 flex-col justify-center py-12">
          <div className="mb-8">
            <h1 className="text-2xl font-extrabold">خوش آمدید 👋</h1>
            <p className="mt-2 text-sm text-muted-foreground">
              برای ادامه وارد حساب کاربری خود شوید.
            </p>
          </div>
          <div className="rounded-2xl border bg-card p-6 shadow-sm">
            <LoginForm
              defaultTenant={defaultTenant}
              next={next}
              notice={reason ? notices[reason] : undefined}
            />
          </div>
          <p className="mt-6 text-center text-sm text-muted-foreground">
            حساب کاربری ندارید؟{" "}
            <span className="font-medium text-primary">با مدیر سیستم تماس بگیرید</span>
          </p>
        </div>

        <p className="text-center text-xs text-muted-foreground">
          © {new Intl.NumberFormat("fa-IR", { useGrouping: false }).format(new Date().getFullYear())} نبیولا — همهٔ حقوق محفوظ است.
        </p>
      </main>

      {/* brand side */}
      <aside className="relative hidden overflow-hidden bg-[oklch(0.2_0.045_168)] p-12 text-[oklch(0.95_0.01_168)] lg:flex lg:flex-col lg:justify-between">
        <div
          aria-hidden
          className="absolute -top-32 -end-32 size-[28rem] rounded-full bg-[oklch(0.82_0.16_160)]/20 blur-3xl"
        />
        <div
          aria-hidden
          className="absolute -bottom-40 -start-24 size-[26rem] rounded-full bg-[oklch(0.78_0.15_80)]/15 blur-3xl"
        />
        <div
          aria-hidden
          className="absolute inset-0 opacity-[0.07] [background-image:radial-gradient(currentColor_1px,transparent_1px)] [background-size:22px_22px]"
        />

        <div className="relative">
          <span className="inline-flex items-center rounded-full border border-white/15 bg-white/5 px-3 py-1 text-xs">
            پنل مدیریت نسل جدید
          </span>
        </div>

        <div className="relative max-w-md">
          <h2 className="text-4xl leading-snug font-black">
            کسب‌وکارتان را
            <br />
            <span className="text-[oklch(0.82_0.16_160)]">هوشمندانه</span> مدیریت کنید.
          </h2>
          <ul className="mt-10 grid gap-5">
            {features.map((f) => (
              <li key={f.title} className="flex gap-4">
                <span className="grid size-11 shrink-0 place-items-center rounded-xl bg-white/8 text-[oklch(0.82_0.16_160)]">
                  <f.icon className="size-5" />
                </span>
                <div>
                  <div className="font-semibold">{f.title}</div>
                  <div className="text-sm text-[oklch(0.74_0.035_168)]">{f.text}</div>
                </div>
              </li>
            ))}
          </ul>
        </div>

        <div className="relative text-sm text-[oklch(0.74_0.035_168)]">
          «نبیولا کار ما را ساده‌تر و سریع‌تر کرده است.»
        </div>
      </aside>
    </div>
  );
}
