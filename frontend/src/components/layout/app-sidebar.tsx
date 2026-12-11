import { AppSwitcher } from "@/components/layout/app-switcher";
import { NavMain } from "@/components/layout/nav-main";
import { NavUser } from "@/components/layout/nav-user";
import {
  Sidebar,
  SidebarContent,
  SidebarFooter,
  SidebarHeader,
} from "@/components/ui/sidebar";
import { siteConfig } from "@/config/nav";

export function AppSidebar({
  user,
  ...props
}: React.ComponentProps<typeof Sidebar> & { user: { name: string; role: string; initials: string } }) {
  return (
    <Sidebar collapsible="icon" {...props}>
      <SidebarHeader className="h-16 shrink-0 justify-center border-b p-0 px-7 group-data-[collapsible=icon]:px-0">
        <div className="flex items-center gap-3 group-data-[collapsible=icon]:justify-center">
          <div className="grid size-9 shrink-0 place-items-center rounded-[10px] bg-primary text-[22px] leading-none font-black text-primary-foreground">
            <span className="-mt-1">ن</span>
          </div>
          <div className="leading-tight group-data-[collapsible=icon]:hidden">
            <div className="text-[17px] font-extrabold">{siteConfig.name}</div>
            <div className="mt-0.5 text-[11.5px] font-medium text-sidebar-muted">
              {siteConfig.description}
            </div>
          </div>
        </div>
      </SidebarHeader>
      <SidebarHeader className="p-4 pb-0 group-data-[collapsible=icon]:px-2">
        <NavUser user={user} wide />
      </SidebarHeader>
      <SidebarContent className="px-2 pt-3">
        <NavMain />
      </SidebarContent>
      <SidebarFooter className="border-t p-4 group-data-[collapsible=icon]:px-2">
        <AppSwitcher />
      </SidebarFooter>
    </Sidebar>
  );
}
