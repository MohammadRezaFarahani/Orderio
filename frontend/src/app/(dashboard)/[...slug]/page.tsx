import { Construction } from "lucide-react";
import { notFound } from "next/navigation";

import { getNavRoutes } from "@/config/nav";

export const dynamicParams = false;

export function generateStaticParams() {
  return getNavRoutes().map((r) => ({ slug: r.href.split("/").filter(Boolean) }));
}

export default async function SectionPage({
  params,
}: {
  params: Promise<{ slug: string[] }>;
}) {
  const { slug } = await params;
  const route = getNavRoutes().find((r) => r.href === `/${slug.join("/")}`);
  if (!route) notFound();

  return (
    <div className="flex flex-1 flex-col items-center justify-center gap-3 rounded-xl border border-dashed p-8 text-center">
      <Construction className="size-8 text-muted-foreground" />
      <h1 className="text-xl font-bold">{route.title}</h1>
      <p className="text-sm text-muted-foreground">
        این صفحه هنوز پیاده‌سازی نشده است.
      </p>
    </div>
  );
}
