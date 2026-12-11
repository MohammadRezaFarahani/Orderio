import type { Metadata } from "next";

import { ErrorState } from "@/components/common/states";
import { PasswordForm, ProfileForm } from "@/components/profile/profile-forms";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { messageFor } from "@/lib/api/error-messages";
import { getMe } from "@/lib/api/users";
import { verifySession } from "@/lib/auth/session";
import { formatDate, initialsOf, roleLabel } from "@/lib/format";

export const metadata: Metadata = { title: "پروفایل من | نبیولا" };

export default async function ProfilePage() {
  await verifySession();

  const result = await getMe();
  if (!result.ok) return <ErrorState message={messageFor(result.problem.status, result.problem.code)} />;
  const me = result.data;

  return (
    <div className="mx-auto grid w-full max-w-3xl gap-6">
      <Card>
        <CardContent className="flex flex-wrap items-center gap-4">
          <span className="grid size-16 place-items-center rounded-full bg-primary/10 text-2xl font-bold text-primary">
            {initialsOf(me.firstName, me.lastName)}
          </span>
          <div className="grid gap-1">
            <h1 className="text-xl font-bold">
              {me.firstName} {me.lastName}
            </h1>
            <div className="flex flex-wrap items-center gap-2">
              {me.roles.map((role) => (
                <Badge key={role}>{roleLabel(role)}</Badge>
              ))}
              <span className="text-xs text-muted-foreground">عضویت از {formatDate(me.createdAt)}</span>
              <span className="text-xs text-muted-foreground">آخرین ورود {formatDate(me.lastLoginAt, true)}</span>
            </div>
          </div>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>اطلاعات حساب</CardTitle>
          <CardDescription>نام نمایشی شما در پنل.</CardDescription>
        </CardHeader>
        <CardContent>
          <ProfileForm firstName={me.firstName} lastName={me.lastName} email={me.email} />
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>تغییر رمز عبور</CardTitle>
          <CardDescription>برای امنیت بیشتر رمز قوی انتخاب کنید.</CardDescription>
        </CardHeader>
        <CardContent>
          <PasswordForm />
        </CardContent>
      </Card>
    </div>
  );
}
