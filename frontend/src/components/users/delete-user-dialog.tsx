"use client";

import * as React from "react";
import { Loader2 } from "lucide-react";

import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { FormMessage } from "@/components/ui/field";
import { deleteUserAction } from "@/app/(dashboard)/users/actions";
import type { UserResponse } from "@/lib/api/types";

function DeleteForm({ user, onDone }: { user: UserResponse; onDone: () => void }) {
  const [state, action, pending] = React.useActionState(deleteUserAction, undefined);

  React.useEffect(() => {
    if (state?.ok) onDone();
  }, [state, onDone]);

  return (
    <form action={action} className="grid gap-4">
      <input type="hidden" name="id" value={user.id} />
      <FormMessage state={state} />
      <DialogFooter>
        <DialogClose asChild>
          <Button type="button" variant="outline">
            انصراف
          </Button>
        </DialogClose>
        <Button type="submit" variant="destructive" disabled={pending}>
          {pending ? <Loader2 className="animate-spin" /> : null}
          حذف کاربر
        </Button>
      </DialogFooter>
    </form>
  );
}

export function DeleteUserDialog({
  user,
  open,
  onOpenChange,
}: {
  user: UserResponse;
  open: boolean;
  onOpenChange: (open: boolean) => void;
}) {
  const close = React.useCallback(() => onOpenChange(false), [onOpenChange]);

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent role="alertdialog" className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>حذف کاربر</DialogTitle>
          <DialogDescription>
            «{user.firstName} {user.lastName}» ({user.email}) برای همیشه حذف می‌شود. این عمل قابل بازگشت نیست.
          </DialogDescription>
        </DialogHeader>
        <DeleteForm user={user} onDone={close} />
      </DialogContent>
    </Dialog>
  );
}
