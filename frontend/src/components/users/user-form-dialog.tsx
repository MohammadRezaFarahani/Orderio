"use client";

import * as React from "react";
import { Loader2, UserPlus } from "lucide-react";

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
import { createUserAction, updateUserAction } from "@/app/(dashboard)/users/actions";
import type { UserResponse } from "@/lib/api/types";
import { ASSIGNABLE_ROLES } from "@/lib/auth/constants";
import { roleLabel } from "@/lib/format";

type Props = {
  mode: "create" | "edit";
  user?: UserResponse;
  /** The signed-in admin editing their own account can't deactivate or demote themselves. */
  isSelf?: boolean;
  onDone: () => void;
};

/** The form lives inside the dialog content, so its state resets every time the dialog opens. */
function UserForm({ mode, user, isSelf, onDone }: Props) {
  const [state, action, pending] = React.useActionState(
    mode === "create" ? createUserAction : updateUserAction,
    undefined,
  );

  React.useEffect(() => {
    if (state?.ok) onDone();
  }, [state, onDone]);

  const errors = state?.fieldErrors ?? {};
  const v = state?.values;
  const selectedRoles = v?.roles !== undefined ? v.roles.split(",").filter(Boolean) : (user?.roles ?? ["User"]);
  const isActive = v ? v.isActive === "on" : (user?.isActive ?? true);

  return (
    <form action={action} className="grid gap-4" noValidate>
      {mode === "edit" ? <input type="hidden" name="id" value={user?.id} /> : null}

      <div className="grid gap-4 sm:grid-cols-2">
        <Field label="نام" htmlFor="firstName" error={errors.firstName}>
          <Input id="firstName" name="firstName" autoComplete="off" defaultValue={v?.firstName ?? user?.firstName} {...invalidProps("firstName", errors.firstName)} />
        </Field>
        <Field label="نام خانوادگی" htmlFor="lastName" error={errors.lastName}>
          <Input id="lastName" name="lastName" autoComplete="off" defaultValue={v?.lastName ?? user?.lastName} {...invalidProps("lastName", errors.lastName)} />
        </Field>
      </div>

      <Field label="ایمیل" htmlFor="email" error={errors.email} hint={mode === "edit" ? "ایمیل قابل تغییر نیست." : undefined}>
        <Input
          id="email"
          name="email"
          type="email"
          dir="ltr"
          className="text-start"
          autoComplete="off"
          defaultValue={v?.email ?? user?.email}
          readOnly={mode === "edit"}
          {...invalidProps("email", errors.email)}
        />
      </Field>

      {mode === "create" ? (
        <Field label="رمز عبور" htmlFor="password" error={errors.password} hint="حداقل ۸ کاراکتر، شامل حرف بزرگ، کوچک و عدد.">
          <Input id="password" name="password" type="password" dir="ltr" className="text-start" autoComplete="new-password" {...invalidProps("password", errors.password)} />
        </Field>
      ) : null}

      <fieldset className="grid gap-2">
        <legend className="mb-1 text-sm font-medium">نقش‌ها</legend>
        <div className="flex flex-wrap gap-4">
          {ASSIGNABLE_ROLES.map((role) => (
            <label key={role} className="flex cursor-pointer items-center gap-2 text-sm">
              <input
                type="checkbox"
                name="roles"
                value={role}
                defaultChecked={selectedRoles.includes(role)}
                // an admin keeps their own Admin role (the backend refuses otherwise)
                readOnly={isSelf && role === "Admin"}
                onClick={isSelf && role === "Admin" ? (e) => e.preventDefault() : undefined}
                className="size-4 accent-primary"
              />
              {roleLabel(role)}
            </label>
          ))}
        </div>
        {errors.roles ? (
          <p role="alert" className="text-xs text-destructive">
            {errors.roles}
          </p>
        ) : null}
      </fieldset>

      {mode === "edit" ? (
        <label className="flex cursor-pointer items-center gap-2 text-sm">
          <input
            type="checkbox"
            name="isActive"
            defaultChecked={isActive}
            onClick={isSelf ? (e) => e.preventDefault() : undefined}
            className="size-4 accent-primary"
          />
          حساب فعال باشد
          {isSelf ? <span className="text-xs text-muted-foreground">(حساب خودتان را نمی‌توانید غیرفعال کنید)</span> : null}
        </label>
      ) : null}

      <FormMessage state={state} />

      <DialogFooter>
        <Button type="submit" disabled={pending}>
          {pending ? <Loader2 className="animate-spin" /> : null}
          {mode === "create" ? "ساخت کاربر" : "ذخیره‌ی تغییرات"}
        </Button>
      </DialogFooter>
    </form>
  );
}

export function UserFormDialog({
  mode,
  user,
  isSelf,
  open,
  onOpenChange,
}: Omit<Props, "onDone"> & { open: boolean; onOpenChange: (open: boolean) => void }) {
  const close = React.useCallback(() => onOpenChange(false), [onOpenChange]);

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{mode === "create" ? "کاربر جدید" : "ویرایش کاربر"}</DialogTitle>
          <DialogDescription>
            {mode === "create" ? "کاربر در همین سازمان ساخته می‌شود." : user?.email}
          </DialogDescription>
        </DialogHeader>
        <UserForm mode={mode} user={user} isSelf={isSelf} onDone={close} />
      </DialogContent>
    </Dialog>
  );
}

export function CreateUserButton() {
  const [open, setOpen] = React.useState(false);
  return (
    <>
      <Button onClick={() => setOpen(true)}>
        <UserPlus />
        کاربر جدید
      </Button>
      <UserFormDialog mode="create" open={open} onOpenChange={setOpen} />
    </>
  );
}

