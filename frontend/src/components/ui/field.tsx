import * as React from "react";

import { cn } from "@/lib/utils";

/** Label + control + error message, wired for accessibility (`aria-describedby`). */
function Field({
  label,
  htmlFor,
  error,
  hint,
  className,
  children,
}: {
  label: string;
  htmlFor: string;
  error?: string;
  hint?: string;
  className?: string;
  children: React.ReactNode;
}) {
  return (
    <div className={cn("grid gap-2", className)}>
      <label htmlFor={htmlFor} className="text-sm font-medium">
        {label}
      </label>
      {children}
      {hint && !error ? <p className="text-xs text-muted-foreground">{hint}</p> : null}
      {error ? (
        <p id={`${htmlFor}-error`} role="alert" className="text-xs text-destructive">
          {error}
        </p>
      ) : null}
    </div>
  );
}

/** Props to spread on the control so it is flagged invalid and linked to its error. */
function invalidProps(id: string, error?: string) {
  return error ? ({ "aria-invalid": true, "aria-describedby": `${id}-error` } as const) : {};
}

function FormMessage({ state }: { state?: { ok?: boolean; message?: string } }) {
  if (!state?.message) return null;
  const success = state.ok;
  return (
    <p
      role={success ? "status" : "alert"}
      className={cn(
        "rounded-lg px-3 py-2 text-sm",
        success ? "bg-ok/10 text-ok" : "bg-destructive/10 text-destructive",
      )}
    >
      {state.message}
    </p>
  );
}

export { Field, FormMessage, invalidProps };
