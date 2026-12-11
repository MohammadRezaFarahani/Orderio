"use client";

import * as React from "react";
import {
  Calculator,
  Check,
  ChevronsUpDown,
  Contact,
  LayoutGrid,
  Store,
} from "lucide-react";

import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  useSidebar,
} from "@/components/ui/sidebar";

const apps = [
  { id: "admin", name: "پنل مدیریت", sub: "مدیریت کسب‌وکار", icon: LayoutGrid },
  { id: "shop", name: "فروشگاه", sub: "سفارش و محصولات", icon: Store },
  { id: "crm", name: "مشتریان", sub: "ارتباط با مشتری", icon: Contact },
  { id: "books", name: "حسابداری", sub: "صورتحساب و مالی", icon: Calculator },
];

export function AppSwitcher() {
  const [current, setCurrent] = React.useState("admin");
  const { isMobile } = useSidebar();
  const app = apps.find((a) => a.id === current)!;

  return (
    <SidebarMenu>
      <SidebarMenuItem>
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <SidebarMenuButton
              aria-label="تغییر اپلیکیشن"
              className="h-auto gap-3 rounded-2xl border bg-card p-2.5 hover:border-primary/40 hover:bg-card group-data-[collapsible=icon]:border-transparent group-data-[collapsible=icon]:bg-transparent group-data-[collapsible=icon]:hover:bg-sidebar-accent! group-data-[collapsible=icon]:size-11! group-data-[collapsible=icon]:p-0!"
            >
              <span className="grid size-10 shrink-0 place-items-center rounded-xl bg-primary/10 text-primary group-data-[collapsible=icon]:size-9">
                <app.icon className="size-5!" />
              </span>
              <span className="min-w-0 flex-1 text-start leading-tight group-data-[collapsible=icon]:hidden">
                <span className="block text-[11.5px] text-sidebar-muted">اپلیکیشن</span>
                <span className="mt-0.5 block truncate text-[14.5px] font-semibold">
                  {app.name}
                </span>
              </span>
              <ChevronsUpDown className="size-4! text-sidebar-muted group-data-[collapsible=icon]:hidden" />
            </SidebarMenuButton>
          </DropdownMenuTrigger>
          <DropdownMenuContent
            className="w-64 rounded-xl p-1.5"
            side={isMobile ? "top" : "top"}
            align="start"
            sideOffset={10}
          >
            <DropdownMenuLabel className="text-[11.5px] font-semibold text-muted-foreground">
              اپلیکیشن‌های شما
            </DropdownMenuLabel>
            {apps.map((a) => (
              <DropdownMenuItem key={a.id} className="gap-3" onClick={() => setCurrent(a.id)}>
                <span className="grid size-9 shrink-0 place-items-center rounded-lg bg-muted text-muted-foreground">
                  <a.icon className="size-[18px]" />
                </span>
                <span className="min-w-0 flex-1 leading-tight">
                  <span className="block text-[14px] font-medium">{a.name}</span>
                  <span className="block text-[12px] text-muted-foreground">{a.sub}</span>
                </span>
                {a.id === current && <Check className="size-4 text-primary" />}
              </DropdownMenuItem>
            ))}
          </DropdownMenuContent>
        </DropdownMenu>
      </SidebarMenuItem>
    </SidebarMenu>
  );
}
