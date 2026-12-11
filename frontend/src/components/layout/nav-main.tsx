"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { ChevronDown } from "lucide-react";

import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "@/components/ui/collapsible";
import {
  SidebarGroup,
  SidebarGroupLabel,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  SidebarMenuSub,
  SidebarMenuSubButton,
  SidebarMenuSubItem,
} from "@/components/ui/sidebar";
import { useSession } from "@/components/auth/session-provider";
import { canAccess, navGroups } from "@/config/nav";

const itemBase =
  "h-11 gap-3 rounded-xl px-3 text-[15px] font-medium text-sidebar-muted hover:bg-sidebar-accent hover:text-sidebar-foreground active:scale-[0.98] data-[active=true]:bg-sidebar-primary/10 data-[active=true]:font-medium data-[active=true]:text-sidebar-primary data-[active=true]:hover:bg-sidebar-primary/10 [&>svg]:size-5 [&>svg]:stroke-[1.8] data-[active=true]:[&>svg]:stroke-[2.2] [&>svg]:transition-transform [&>svg]:duration-200 hover:[&>svg]:scale-110 group-data-[collapsible=icon]:size-11! group-data-[collapsible=icon]:justify-center group-data-[collapsible=icon]:p-0!";

function isActive(pathname: string, href: string) {
  return href === "/" ? pathname === "/" : pathname.startsWith(href);
}

export function NavMain() {
  const pathname = usePathname();
  const { roles } = useSession();
  const groups = navGroups
    .map((group) => ({ ...group, items: group.items.filter((item) => canAccess(roles, item.roles)) }))
    .filter((group) => group.items.length > 0);

  return (
    <>
      {groups.map((group) => (
        <SidebarGroup key={group.label} className="py-0 pb-5">
          <SidebarGroupLabel className="mb-1 h-auto px-3 text-[12px] font-semibold text-sidebar-muted">
            {group.label}
          </SidebarGroupLabel>
          <SidebarMenu className="gap-1">
            {group.items.map((item) =>
              item.items ? (
                <Collapsible
                  key={item.title}
                  asChild
                  defaultOpen={isActive(pathname, item.href)}
                  className="group/collapsible"
                >
                  <SidebarMenuItem>
                    <CollapsibleTrigger asChild>
                      <SidebarMenuButton
                        tooltip={item.title}
                        className={`${itemBase} ${
                          isActive(pathname, item.href)
                            ? "text-sidebar-foreground [&>svg:first-child]:text-sidebar-primary"
                            : ""
                        }`}
                      >
                        {item.icon && <item.icon />}
                        <span>{item.title}</span>
                        <ChevronDown className="ms-auto size-[15px]! transition-transform duration-300 group-data-[state=open]/collapsible:rotate-180" />
                      </SidebarMenuButton>
                    </CollapsibleTrigger>
                    <CollapsibleContent>
                      <SidebarMenuSub className="mx-0 ms-[21px] gap-0.5 ps-0 pt-1">
                        {item.items.map((sub) => (
                          <SidebarMenuSubItem key={sub.href}>
                            <SidebarMenuSubButton
                              asChild
                              isActive={pathname === sub.href}
                              className="h-10 rounded-xl ps-5 pe-3 text-[14.5px] text-sidebar-muted hover:text-sidebar-foreground data-[active=true]:bg-sidebar-primary/10 data-[active=true]:font-semibold data-[active=true]:text-sidebar-primary"
                            >
                              <Link href={sub.href}>
                                <span>{sub.title}</span>
                              </Link>
                            </SidebarMenuSubButton>
                          </SidebarMenuSubItem>
                        ))}
                      </SidebarMenuSub>
                    </CollapsibleContent>
                  </SidebarMenuItem>
                </Collapsible>
              ) : (
                <SidebarMenuItem key={item.title}>
                  <SidebarMenuButton
                    asChild
                    tooltip={item.title}
                    isActive={isActive(pathname, item.href)}
                    className={itemBase}
                  >
                    <Link href={item.href}>
                      {item.icon && <item.icon />}
                      <span>{item.title}</span>
                    </Link>
                  </SidebarMenuButton>
                </SidebarMenuItem>
              ),
            )}
          </SidebarMenu>
        </SidebarGroup>
      ))}
    </>
  );
}
