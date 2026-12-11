import { messageFor } from "@/lib/api/error-messages";
import type { ApiProblem } from "@/lib/api/types";

/** Result of a form Server Action (consumed with useActionState). */
export type FormState =
  | {
      ok?: boolean;
      /** Form-level message (success or error). */
      message?: string;
      /** Field name -> message. */
      fieldErrors?: Record<string, string>;
      /** Submitted values to re-populate the form after an error (never passwords). */
      values?: Record<string, string>;
    }
  | undefined;

const camel = (s: string) => s.charAt(0).toLowerCase() + s.slice(1);

/**
 * Converts a backend problem into form state:
 * validation errors whose `code` matches a form field become field errors,
 * everything else becomes a form-level message (in Persian).
 */
export function problemToState(
  problem: ApiProblem,
  fields: readonly string[],
  values?: Record<string, string>,
): FormState {
  const fieldErrors: Record<string, string> = {};
  const general: string[] = [];

  for (const e of problem.errors ?? []) {
    const field = camel(e.code);
    if (fields.includes(field)) {
      fieldErrors[field] = fieldErrors[field] ? `${fieldErrors[field]}؛ ${e.description}` : e.description;
    } else {
      general.push(e.description);
    }
  }

  const hasFieldErrors = Object.keys(fieldErrors).length > 0;
  const message =
    general.length > 0
      ? general.join(" ")
      : hasFieldErrors
        ? undefined
        : messageFor(problem.status, problem.code);

  return { ok: false, message, fieldErrors: hasFieldErrors ? fieldErrors : undefined, values };
}
