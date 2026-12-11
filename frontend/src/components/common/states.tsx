import { AlertTriangle, ShieldAlert } from "lucide-react";

import { Card, CardContent } from "@/components/ui/card";

export function ForbiddenState() {
  return (
    <Card>
      <CardContent className="flex flex-col items-center gap-3 py-10 text-center">
        <ShieldAlert className="size-8 text-muted-foreground" />
        <h1 className="text-lg font-bold">دسترسی ندارید</h1>
        <p className="text-sm text-muted-foreground">برای مشاهده‌ی این بخش به نقش دیگری نیاز دارید.</p>
      </CardContent>
    </Card>
  );
}

export function ErrorState({ message }: { message: string }) {
  return (
    <Card>
      <CardContent className="flex flex-col items-center gap-3 py-10 text-center">
        <AlertTriangle className="size-8 text-destructive" />
        <h1 className="text-lg font-bold">دریافت اطلاعات ممکن نشد</h1>
        <p role="alert" className="text-sm text-muted-foreground">
          {message}
        </p>
      </CardContent>
    </Card>
  );
}
