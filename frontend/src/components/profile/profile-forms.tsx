"use client";

import * as React from "react";
import { Loader2 } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Field, FormMessage, invalidProps } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { changePasswordAction, updateProfileAction } from "@/app/(dashboard)/profile/actions";

export function ProfileForm({ firstName, lastName, email }: { firstName: string; lastName: string; email: string }) {
  const [state, action, pending] = React.useActionState(updateProfileAction, undefined);
  const errors = state?.fieldErrors ?? {};

  return (
    <form action={action} className="grid gap-4" noValidate>
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="نام" htmlFor="firstName" error={errors.firstName}>
          <Input id="firstName" name="firstName" defaultValue={state?.values?.firstName ?? firstName} {...invalidProps("firstName", errors.firstName)} />
        </Field>
        <Field label="نام خانوادگی" htmlFor="lastName" error={errors.lastName}>
          <Input id="lastName" name="lastName" defaultValue={state?.values?.lastName ?? lastName} {...invalidProps("lastName", errors.lastName)} />
        </Field>
      </div>
      <Field label="ایمیل" htmlFor="email" hint="ایمیل قابل تغییر نیست.">
        <Input id="email" dir="ltr" className="text-start" value={email} readOnly />
      </Field>
      <FormMessage state={state} />
      <div>
        <Button type="submit" disabled={pending}>
          {pending ? <Loader2 className="animate-spin" /> : null}
          ذخیره‌ی تغییرات
        </Button>
      </div>
    </form>
  );
}

export function PasswordForm() {
  const [state, action, pending] = React.useActionState(changePasswordAction, undefined);
  const errors = state?.fieldErrors ?? {};

  return (
    <form action={action} className="grid gap-4" noValidate>
      <Field label="رمز عبور فعلی" htmlFor="currentPassword" error={errors.currentPassword}>
        <Input id="currentPassword" name="currentPassword" type="password" dir="ltr" className="text-start" autoComplete="current-password" {...invalidProps("currentPassword", errors.currentPassword)} />
      </Field>
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="رمز عبور جدید" htmlFor="newPassword" error={errors.newPassword} hint="حداقل ۸ کاراکتر، شامل حرف بزرگ، کوچک و عدد.">
          <Input id="newPassword" name="newPassword" type="password" dir="ltr" className="text-start" autoComplete="new-password" {...invalidProps("newPassword", errors.newPassword)} />
        </Field>
        <Field label="تکرار رمز جدید" htmlFor="confirmPassword" error={errors.confirmPassword}>
          <Input id="confirmPassword" name="confirmPassword" type="password" dir="ltr" className="text-start" autoComplete="new-password" {...invalidProps("confirmPassword", errors.confirmPassword)} />
        </Field>
      </div>
      <p className="text-xs text-muted-foreground">بعد از تغییر رمز، از همه‌ی دستگاه‌ها خارج می‌شوید و باید دوباره وارد شوید.</p>
      <FormMessage state={state} />
      <div>
        <Button type="submit" variant="outline" disabled={pending}>
          {pending ? <Loader2 className="animate-spin" /> : null}
          تغییر رمز عبور
        </Button>
      </div>
    </form>
  );
}
