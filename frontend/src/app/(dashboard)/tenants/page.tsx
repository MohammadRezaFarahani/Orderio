import type { Metadata } from "next";

import { ErrorState, ForbiddenState } from "@/components/common/states";
import { CreateTenantButton } from "@/components/tenants/create-tenant-dialog";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { messageFor } from "@/lib/api/error-messages";
import { listTenants } from "@/lib/api/tenants";
import { verifySession } from "@/lib/auth/session";
import { faNumber, formatDate } from "@/lib/format";

export const metadata: Metadata = { title: "سازمان‌ها | نبیولا" };

export default async function TenantsPage() {
  const session = await verifySession();
  if (!session.isSuperAdmin) return <ForbiddenState />;

  const result = await listTenants();
  if (!result.ok) return <ErrorState message={messageFor(result.problem.status, result.problem.code)} />;

  return (
    <Card>
      <CardHeader className="gap-4 sm:flex sm:items-start sm:justify-between">
        <div className="grid gap-1">
          <CardTitle className="text-lg">سازمان‌ها</CardTitle>
          <CardDescription>{faNumber.format(result.data.length)} سازمان ثبت شده است</CardDescription>
        </div>
        <CreateTenantButton />
      </CardHeader>
      <CardContent>
        <Table>
          <TableHeader>
            <TableRow className="hover:bg-transparent">
              <TableHead>کد</TableHead>
              <TableHead>نام</TableHead>
              <TableHead>وضعیت</TableHead>
              <TableHead>تاریخ ساخت</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {result.data.map((tenant) => (
              <TableRow key={tenant.id}>
                <TableCell dir="ltr" className="text-start font-medium">
                  {tenant.code}
                </TableCell>
                <TableCell>{tenant.name}</TableCell>
                <TableCell>
                  <Badge variant={tenant.isActive ? "success" : "destructive"}>{tenant.isActive ? "فعال" : "غیرفعال"}</Badge>
                </TableCell>
                <TableCell className="text-muted-foreground">{formatDate(tenant.createdAt)}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </CardContent>
    </Card>
  );
}
