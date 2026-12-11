"use client";

import * as React from "react";
import { Loader2, Plus } from "lucide-react";

import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Field, FormMessage, invalidProps } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { createTenantAction } from "@/app/(dashboard)/tenants/actions";

function TenantForm({ onDone }: { onDone: () => void }) {
  const [state, action, pending] = React.useActionState(createTenantAction, undefined);

  React.useEffect(() => {
    if (state?.ok) onDone();
  }, [state, onDone]);

  const e = state?.fieldErrors ?? {};
  const v = state?.values;

  return (
    <form action={action} className="grid gap-4" noValidate>
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="کد سازمان" htmlFor="code" error={e.code} hint="حروف کوچک انگلیسی، عدد و خط تیره">
          <Input id="code" name="code" dir="ltr" className="text-start" placeholder="acme" defaultValue={v?.code} {...invalidProps("code", e.code)} />
        </Field>
        <Field label="نام سازمان" htmlFor="name" error={e.name}>
          <Input id="name" name="name" defaultValue={v?.name} {...invalidProps("name", e.name)} />
        </Field>
      </div>

      <p className="border-t pt-4 text-sm font-medium">مدیر اولیه‌ی سازمان</p>
      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="نام" htmlFor="adminFirstName" error={e.adminFirstName}>
          <Input id="adminFirstName" name="adminFirstName" defaultValue={v?.adminFirstName} {...invalidProps("adminFirstName", e.adminFirstName)} />
        </Field>
        <Field label="نام خانوادگی" htmlFor="adminLastName" error={e.adminLastName}>
          <Input id="adminLastName" name="adminLastName" defaultValue={v?.adminLastName} {...invalidProps("adminLastName", e.adminLastName)} />
        </Field>
      </div>
      <Field label="ایمیل" htmlFor="adminEmail" error={e.adminEmail}>
        <Input id="adminEmail" name="adminEmail" type="email" dir="ltr" className="text-start" defaultValue={v?.adminEmail} {...invalidProps("adminEmail", e.adminEmail)} />
      </Field>
      <Field label="رمز عبور" htmlFor="adminPassword" error={e.adminPassword} hint="حداقل ۸ کاراکتر، شامل حرف بزرگ، کوچک و عدد.">
        <Input id="adminPassword" name="adminPassword" type="password" dir="ltr" className="text-start" autoComplete="new-password" {...invalidProps("adminPassword", e.adminPassword)} />
      </Field>

      <FormMessage state={state} />
      <DialogFooter>
        <Button type="submit" disabled={pending}>
          {pending ? <Loader2 className="animate-spin" /> : null}
          ساخت سازمان
        </Button>
      </DialogFooter>
    </form>
  );
}

export function CreateTenantButton() {
  const [open, setOpen] = React.useState(false);
  const close = React.useCallback(() => setOpen(false), []);

  return (
    <>
      <Button onClick={() => setOpen(true)}>
        <Plus />
        سازمان جدید
      </Button>
      <Dialog open={open} onOpenChange={setOpen}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>سازمان جدید</DialogTitle>
            <DialogDescription>سازمان همراه با اولین مدیرش ساخته می‌شود.</DialogDescription>
          </DialogHeader>
          <TenantForm onDone={close} />
        </DialogContent>
      </Dialog>
    </>
  );
}
