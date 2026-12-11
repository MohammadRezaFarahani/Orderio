"use client";

import * as React from "react";
import { PanelRight, Search } from "lucide-react";
import { usePathname } from "next/navigation";

import { CommandPalette } from "@/components/layout/command-palette";
import { Notifications } from "@/components/layout/notifications";
import { ThemeToggle } from "@/components/theme-toggle";
import { useSidebar } from "@/components/ui/sidebar";
import { getPageMeta } from "@/config/nav";

export function SiteHeader() {
  const { toggleSidebar, state } = useSidebar();
  const title = getPageMeta(usePathname()).title;
  const [cmd, setCmd] = React.useState(false);

  React.useEffect(() => {
    const h = (e: KeyboardEvent) => {
      if ((e.metaKey || e.ctrlKey) && e.key.toLowerCase() === "k") {
        e.preventDefault();
        setCmd((o) => !o);
      }
    };
    window.addEventListener("keydown", h);
    return () => window.removeEventListener("keydown", h);
  }, []);

  const label = state === "collapsed" ? "باز کردن منو" : "جمع کردن منو";

  return (
    <header className="sticky top-0 z-30 h-16 shrink-0 border-b bg-card/90 backdrop-blur-md">
      <div className="flex h-full w-full items-center gap-3 px-4 sm:px-6">
        <button
          type="button"
          onClick={toggleSidebar}
          aria-label={label}
          title={label}
          className="inline-flex size-8 shrink-0 items-center justify-center rounded-lg text-muted-foreground outline-none transition-colors hover:bg-muted hover:text-foreground focus-visible:ring-2 focus-visible:ring-primary"
        >
          <PanelRight className="size-[18px]" />
        </button>
        <span className="hidden h-4 w-px shrink-0 bg-border lg:block" aria-hidden />
        <h1 className="hidden ps-1 text-[15px] font-semibold sm:block">{title}</h1>
        <button
          onClick={() => setCmd(true)}
          className="mx-auto flex h-9 w-full max-w-md items-center gap-3 rounded-lg border bg-muted px-3 text-[13px] text-muted-foreground outline-none transition-colors hover:border-muted-foreground/50 focus-visible:ring-2 focus-visible:ring-primary"
        >
          <Search className="size-4" />
          <span className="flex-1 text-start">جستجو یا رفتن به…</span>
          <kbd
            dir="ltr"
            className="hidden rounded-md border px-1.5 py-0.5 text-[10px] sm:block"
          >
            Ctrl K
          </kbd>
        </button>
        <div className="flex items-center gap-2">
          <ThemeToggle />
          <Notifications />
        </div>
      </div>
      <CommandPalette open={cmd} setOpen={setCmd} />
    </header>
  );
}
