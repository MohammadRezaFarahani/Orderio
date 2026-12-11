"use client";

import * as React from "react";
import { useRouter } from "next/navigation";
import { CornerDownLeft, LayoutDashboard, Moon, Search } from "lucide-react";
import { Dialog } from "radix-ui";
import { useTheme } from "next-themes";

import { cn } from "@/lib/utils";
import { useSession } from "@/components/auth/session-provider";
import { canAccess, getNavRoutes } from "@/config/nav";

export function CommandPalette({
  open,
  setOpen,
}: {
  open: boolean;
  setOpen: (o: boolean) => void;
}) {
  const router = useRouter();
  const { resolvedTheme, setTheme } = useTheme();
  const { roles } = useSession();
  const [q, setQ] = React.useState("");
  const [idx, setIdx] = React.useState(0);

  const items = [
    { label: "رفتن به داشبورد", icon: LayoutDashboard, run: () => router.push("/") },
    ...getNavRoutes().filter((r) => canAccess(roles, r.roles)).map((r) => ({
      label: `رفتن به ${r.title}`,
      icon: r.icon ?? LayoutDashboard,
      run: () => router.push(r.href),
    })),
    {
      label: "تغییر تم روشن/تیره",
      icon: Moon,
      run: () => setTheme(resolvedTheme === "dark" ? "light" : "dark"),
    },
  ].filter((i) => i.label.includes(q));

  const run = (i: number) => {
    items[i]?.run();
    setOpen(false);
  };

  return (
    <Dialog.Root
      open={open}
      onOpenChange={(o) => {
        setOpen(o);
        if (!o) setQ("");
      }}
    >
      <Dialog.Portal>
        <Dialog.Overlay className="fixed inset-0 z-90 bg-black/40 data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:animate-in data-[state=open]:fade-in-0 dark:bg-black/60" />
        <Dialog.Content
          aria-describedby={undefined}
          className="fixed top-[18vh] left-1/2 z-91 w-[min(36rem,calc(100vw-2rem))] -translate-x-1/2 overflow-hidden rounded-[10px] border bg-popover text-popover-foreground shadow-2xl outline-none data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:animate-in data-[state=open]:fade-in-0"
        >
          <Dialog.Title className="sr-only">جستجوی سریع</Dialog.Title>
          <div className="flex items-center gap-3 border-b px-4">
            <Search className="size-[18px] text-muted-foreground" />
            <input
              autoFocus
              value={q}
              onChange={(e) => {
                setQ(e.target.value);
                setIdx(0);
              }}
              onKeyDown={(e) => {
                if (e.key === "ArrowDown") {
                  e.preventDefault();
                  setIdx((i) => Math.min(i + 1, items.length - 1));
                }
                if (e.key === "ArrowUp") {
                  e.preventDefault();
                  setIdx((i) => Math.max(i - 1, 0));
                }
                if (e.key === "Enter") run(idx);
              }}
              placeholder="یک دستور بنویس یا جستجو کن…"
              className="h-14 w-full bg-transparent text-[15px] outline-none placeholder:text-muted-foreground"
            />
            <kbd
              dir="ltr"
              className="rounded-md border px-1.5 py-0.5 text-[10px] text-muted-foreground"
            >
              ESC
            </kbd>
          </div>
          <div className="max-h-72 overflow-auto p-2">
            {items.length === 0 && (
              <p className="p-6 text-center text-sm text-muted-foreground">
                نتیجه‌ای پیدا نشد
              </p>
            )}
            {items.map((it, i) => (
              <button
                key={it.label}
                onMouseEnter={() => setIdx(i)}
                onClick={() => run(i)}
                className={cn(
                  "flex w-full items-center gap-3 rounded-lg px-3 py-2.5 text-start text-sm",
                  i === idx && "bg-muted",
                )}
              >
                <it.icon
                  className={cn("size-[17px]", i === idx ? "text-primary" : "text-muted-foreground")}
                />
                <span className="flex-1">{it.label}</span>
                {i === idx && <CornerDownLeft className="size-3.5 text-muted-foreground" />}
              </button>
            ))}
          </div>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  );
}
