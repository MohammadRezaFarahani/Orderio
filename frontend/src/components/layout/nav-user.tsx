"use client";

import Link from "next/link";
import { ChevronsUpDown, LogOut, Settings, ShieldCheck, User } from "lucide-react";

import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { logout } from "@/lib/auth/actions";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import {
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  useSidebar,
} from "@/components/ui/sidebar";

export function NavUser({
  user,
}: {
  user: { name: string; role: string; initials: string };
  wide?: boolean;
}) {
  const { isMobile } = useSidebar();

  return (
    <SidebarMenu>
      <SidebarMenuItem>
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <SidebarMenuButton
              className="h-auto gap-2.5 rounded-xl border bg-sidebar-accent p-3 shadow-sm hover:border-primary/40 hover:bg-card data-[state=open]:bg-sidebar-accent group-data-[collapsible=icon]:size-11! group-data-[collapsible=icon]:border-transparent group-data-[collapsible=icon]:bg-transparent group-data-[collapsible=icon]:p-0! group-data-[collapsible=icon]:shadow-none group-data-[collapsible=icon]:hover:bg-sidebar-accent!"
            >
              <span className="relative shrink-0">
                <Avatar className="size-11 group-data-[collapsible=icon]:size-9">
                  <AvatarFallback
                    className="text-[16px] font-semibold text-white"
                    style={{ background: "oklch(0.55 0.09 150)" }}
                  >
                    {user.initials}
                  </AvatarFallback>
                </Avatar>
                <span className="absolute -end-0.5 -bottom-0.5 size-3 rounded-full bg-ok ring-2 ring-sidebar-accent" />
              </span>
              <div className="grid min-w-0 flex-1 text-start leading-tight group-data-[collapsible=icon]:hidden">
                <span className="truncate text-[15px] font-semibold">{user.name}</span>
                <span className="mt-1 flex items-center gap-1.5 text-[12px] text-sidebar-muted">
                  <ShieldCheck className="size-[13px]! text-sidebar-primary" />
                  {user.role}
                </span>
              </div>
              <ChevronsUpDown className="size-4! text-sidebar-muted group-data-[collapsible=icon]:hidden" />
            </SidebarMenuButton>
          </DropdownMenuTrigger>
          <DropdownMenuContent
            className="min-w-52 rounded-xl p-1.5"
            side={isMobile ? "bottom" : "left"}
            align={isMobile ? "start" : "end"}
            sideOffset={10}
          >
            <DropdownMenuItem asChild>
              <Link href="/profile">
                <User className="text-muted-foreground" />
                پروفایل من
              </Link>
            </DropdownMenuItem>
            <DropdownMenuItem asChild>
              <Link href="/settings/general">
                <Settings className="text-muted-foreground" />
                تنظیمات
              </Link>
            </DropdownMenuItem>
            <DropdownMenuSeparator />
            {/* a real <form> so logout also works without JavaScript */}
            <form action={logout}>
              <DropdownMenuItem variant="destructive" asChild>
                <button type="submit" className="w-full">
                  <LogOut />
                  خروج
                </button>
              </DropdownMenuItem>
            </form>
          </DropdownMenuContent>
        </DropdownMenu>
      </SidebarMenuItem>
    </SidebarMenu>
  );
}
