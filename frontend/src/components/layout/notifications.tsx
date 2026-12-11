"use client";

import * as React from "react";
import { Bell, CheckCheck } from "lucide-react";
import { Popover } from "radix-ui";

import { Button } from "@/components/ui/button";
import { cn } from "@/lib/utils";

const notes = [
  { t: "فروش جدید: راه‌اندازی سازمانی", s: "نوید بهرامی · ۴٬۲۰۰ هزار تومان", c: "bg-ok" },
  { t: "مصرف CPU سرور بالای ۸۵٪", s: "eu-west-2 · ۶ دقیقه پیش", c: "bg-warn" },
  { t: "درخواست استرداد وجه", s: "مینا رحیمی · ۷۹ هزار تومان", c: "bg-destructive" },
  { t: "گزارش هفتگی آماده است", s: "درآمد ۱۲٫۴٪ رشد داشته", c: "bg-primary" },
];

export function Notifications() {
  const [unread, setUnread] = React.useState(true);

  return (
    <Popover.Root>
      <Popover.Trigger asChild>
        <Button variant="outline" size="icon" aria-label="اعلان‌ها" className="relative">
          <Bell />
          {unread && (
            <span className="absolute end-2.5 top-2.5 size-2 rounded-full bg-destructive ring-2 ring-popover" />
          )}
        </Button>
      </Popover.Trigger>
      <Popover.Portal>
        <Popover.Content
          align="end"
          sideOffset={10}
          className="z-100 w-[min(22rem,calc(100vw-2rem))] rounded-[10px] border bg-popover p-2 text-popover-foreground shadow-xl outline-none data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=open]:animate-in data-[state=open]:fade-in-0"
        >
          <div className="flex items-center justify-between px-3 py-2">
            <span className="text-sm font-semibold">اعلان‌ها</span>
            <button
              onClick={() => setUnread(false)}
              className="flex items-center gap-1 text-xs text-primary"
            >
              <CheckCheck className="size-3.5" /> خوانده شد
            </button>
          </div>
          {notes.map((n) => (
            <div key={n.t} className="flex gap-3 rounded-lg px-3 py-2.5 hover:bg-muted">
              <span className={cn("mt-2 size-2 shrink-0 rounded-full", n.c, !unread && "opacity-30")} />
              <div>
                <div className="text-sm font-medium">{n.t}</div>
                <div className="text-xs text-muted-foreground">{n.s}</div>
              </div>
            </div>
          ))}
        </Popover.Content>
      </Popover.Portal>
    </Popover.Root>
  );
}
