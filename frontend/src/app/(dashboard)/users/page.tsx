import type { Metadata } from "next";
import Link from "next/link";
import { ChevronLeft, ChevronRight, Search } from "lucide-react";

import { ErrorState, ForbiddenState } from "@/components/common/states";
import { UserRowActions } from "@/components/users/user-row-actions";
import { CreateUserButton } from "@/components/users/user-form-dialog";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { messageFor } from "@/lib/api/error-messages";
import { listUsers } from "@/lib/api/users";
import { verifySession } from "@/lib/auth/session";
import { faNumber, formatDate, initialsOf, roleLabel } from "@/lib/format";

export const metadata: Metadata = { title: "کاربران | نبیولا" };

const PAGE_SIZE = 10;

export default async function UsersPage({
  searchParams,
}: {
  searchParams: Promise<{ q?: string; page?: string }>;
}) {
  const session = await verifySession();
  if (!session.isAdmin) return <ForbiddenState />;

  const params = await searchParams;
  const q = (params.q ?? "").trim();
  const page = Math.max(1, Number.parseInt(params.page ?? "1", 10) || 1);

  const result = await listUsers({ search: q || undefined, page, pageSize: PAGE_SIZE });
  if (!result.ok) return <ErrorState message={messageFor(result.problem.status, result.problem.code)} />;

  const { items, totalCount, totalPages, hasNextPage, hasPreviousPage } = result.data;
  const href = (p: number) => `/users?${new URLSearchParams({ ...(q ? { q } : {}), page: String(p) })}`;

  return (
    <Card>
      <CardHeader className="gap-4 sm:flex sm:items-start sm:justify-between">
        <div className="grid gap-1">
          <CardTitle className="text-lg">کاربران</CardTitle>
          <CardDescription>
            {faNumber.format(totalCount)} کاربر{q ? ` برای «${q}»` : " در این سازمان"}
          </CardDescription>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          <form action="/users" className="relative">
            <Search className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
            <Input name="q" defaultValue={q} placeholder="جستجوی نام یا ایمیل…" aria-label="جستجو" className="w-56 ps-9" />
          </form>
          <CreateUserButton />
        </div>
      </CardHeader>

      <CardContent>
        <Table>
          <TableHeader>
            <TableRow className="hover:bg-transparent">
              <TableHead>کاربر</TableHead>
              <TableHead>نقش‌ها</TableHead>
              <TableHead>وضعیت</TableHead>
              <TableHead>آخرین ورود</TableHead>
              <TableHead>تاریخ ساخت</TableHead>
              <TableHead className="w-12">
                <span className="sr-only">عملیات</span>
              </TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {items.length === 0 ? (
              <TableRow className="hover:bg-transparent">
                <TableCell colSpan={6} className="py-10 text-center text-muted-foreground">
                  {q ? (
                    <>
                      کاربری با این مشخصات پیدا نشد.{" "}
                      <Link href="/users" className="text-primary hover:underline">
                        نمایش همه
                      </Link>
                    </>
                  ) : (
                    "هنوز کاربری ثبت نشده است."
                  )}
                </TableCell>
              </TableRow>
            ) : (
              items.map((user) => (
                <TableRow key={user.id}>
                  <TableCell>
                    <div className="flex items-center gap-3">
                      <span className="grid size-9 shrink-0 place-items-center rounded-full bg-primary/10 text-sm font-semibold text-primary">
                        {initialsOf(user.firstName, user.lastName)}
                      </span>
                      <div className="grid leading-tight">
                        <span className="font-medium">
                          {user.firstName} {user.lastName}
                          {user.id === session.userId ? (
                            <span className="ms-2 text-xs font-normal text-muted-foreground">(شما)</span>
                          ) : null}
                        </span>
                        <span dir="ltr" className="text-start text-xs text-muted-foreground">
                          {user.email}
                        </span>
                      </div>
                    </div>
                  </TableCell>
                  <TableCell>
                    <div className="flex flex-wrap gap-1">
                      {user.roles.map((role) => (
                        <Badge key={role} variant={role === "Admin" ? "default" : "secondary"}>
                          {roleLabel(role)}
                        </Badge>
                      ))}
                    </div>
                  </TableCell>
                  <TableCell>
                    <Badge variant={user.isActive ? "success" : "destructive"}>{user.isActive ? "فعال" : "غیرفعال"}</Badge>
                  </TableCell>
                  <TableCell className="text-muted-foreground">{formatDate(user.lastLoginAt, true)}</TableCell>
                  <TableCell className="text-muted-foreground">{formatDate(user.createdAt)}</TableCell>
                  <TableCell>
                    <UserRowActions user={user} isSelf={user.id === session.userId} />
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>

        {totalPages > 1 ? (
          <nav aria-label="صفحه‌بندی" className="mt-4 flex items-center justify-between gap-2">
            <span className="text-sm text-muted-foreground">
              صفحه {faNumber.format(page)} از {faNumber.format(totalPages)}
            </span>
            <div className="flex gap-2">
              <Button asChild variant="outline" size="sm" aria-disabled={!hasPreviousPage} className={hasPreviousPage ? "" : "pointer-events-none opacity-50"}>
                <Link href={href(page - 1)} aria-label="صفحه‌ی قبل" tabIndex={hasPreviousPage ? undefined : -1}>
                  <ChevronRight />
                  قبلی
                </Link>
              </Button>
              <Button asChild variant="outline" size="sm" aria-disabled={!hasNextPage} className={hasNextPage ? "" : "pointer-events-none opacity-50"}>
                <Link href={href(page + 1)} aria-label="صفحه‌ی بعد" tabIndex={hasNextPage ? undefined : -1}>
                  بعدی
                  <ChevronLeft />
                </Link>
              </Button>
            </div>
          </nav>
        ) : null}
      </CardContent>
    </Card>
  );
}
