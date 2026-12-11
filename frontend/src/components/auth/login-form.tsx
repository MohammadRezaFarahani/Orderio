"use client";

import * as React from "react";
import { Building2, Eye, EyeOff, Loader2, Lock, Mail } from "lucide-react";

import { Button } from "@/components/ui/button";
import { Field, FormMessage, invalidProps } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { login } from "@/lib/auth/actions";

export function LoginForm({
  defaultTenant,
  next,
  notice,
}: {
  defaultTenant: string;
  next?: string;
  notice?: string;
}) {
  const [state, action, pending] = React.useActionState(login, undefined);
  const [show, setShow] = React.useState(false);
  const errors = state?.fieldErrors ?? {};

  return (
    <form action={action} className="grid gap-5" noValidate>
      {next ? <input type="hidden" name="next" value={next} /> : null}

      {notice && !state?.message ? (
        <p role="status" className="rounded-lg bg-muted px-3 py-2 text-sm text-muted-foreground">
          {notice}
        </p>
      ) : null}

      <Field label="کد سازمان" htmlFor="tenant" error={errors.tenant}>
        <div className="relative">
          <Building2 className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            id="tenant"
            name="tenant"
            dir="ltr"
            autoComplete="organization"
            placeholder="acme"
            defaultValue={state?.values?.tenant ?? defaultTenant}
            className="h-11 ps-10 text-start"
            {...invalidProps("tenant", errors.tenant)}
          />
        </div>
      </Field>

      <Field label="ایمیل" htmlFor="email" error={errors.email}>
        <div className="relative">
          <Mail className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            id="email"
            name="email"
            type="email"
            dir="ltr"
            autoComplete="email"
            placeholder="name@company.com"
            defaultValue={state?.values?.email}
            className="h-11 ps-10 text-start"
            {...invalidProps("email", errors.email)}
          />
        </div>
      </Field>

      <Field label="رمز عبور" htmlFor="password" error={errors.password}>
        <div className="relative">
          <Lock className="pointer-events-none absolute start-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            id="password"
            name="password"
            type={show ? "text" : "password"}
            dir="ltr"
            autoComplete="current-password"
            placeholder="••••••••"
            className="h-11 px-10 text-start"
            {...invalidProps("password", errors.password)}
          />
          <button
            type="button"
            onClick={() => setShow((s) => !s)}
            aria-label={show ? "پنهان کردن رمز" : "نمایش رمز"}
            className="absolute end-3 top-1/2 -translate-y-1/2 text-muted-foreground transition-colors hover:text-foreground"
          >
            {show ? <EyeOff className="size-4" /> : <Eye className="size-4" />}
          </button>
        </div>
      </Field>

      <label className="flex cursor-pointer items-center gap-2 text-sm text-muted-foreground">
        <input type="checkbox" name="remember" className="size-4 accent-primary" />
        مرا به خاطر بسپار
      </label>

      <FormMessage state={state} />

      <Button type="submit" size="lg" className="h-11 w-full text-[15px]" disabled={pending}>
        {pending ? <Loader2 className="animate-spin" /> : null}
        {pending ? "در حال ورود…" : "ورود به پنل"}
      </Button>
    </form>
  );
}
