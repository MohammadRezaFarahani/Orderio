import { DollarSign, ShoppingBag, TrendingUp, Users } from "lucide-react";

import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";

const fa = new Intl.NumberFormat("fa-IR");

const stats = [
  { title: "درآمد ماه", value: `${fa.format(248_500_000)} تومان`, change: "+۱۲٪", icon: DollarSign },
  { title: "سفارش‌ها", value: fa.format(1284), change: "+۸٪", icon: ShoppingBag },
  { title: "کاربران فعال", value: fa.format(5392), change: "+۳٪", icon: Users },
  { title: "نرخ تبدیل", value: "۳٫۴٪", change: "+۰٫۵٪", icon: TrendingUp },
];

const orders = [
  { id: "#۱۰۴۲", customer: "علی رضایی", amount: 1_250_000, status: "تکمیل‌شده" },
  { id: "#۱۰۴۱", customer: "سارا محمدی", amount: 890_000, status: "در حال پردازش" },
  { id: "#۱۰۴۰", customer: "رضا کریمی", amount: 3_400_000, status: "تکمیل‌شده" },
  { id: "#۱۰۳۹", customer: "مریم احمدی", amount: 560_000, status: "لغو شده" },
  { id: "#۱۰۳۸", customer: "حسین نوری", amount: 2_100_000, status: "در حال پردازش" },
];

const statusStyle: Record<string, string> = {
  "تکمیل‌شده": "bg-primary/10 text-primary",
  "در حال پردازش": "bg-muted text-muted-foreground",
  "لغو شده": "bg-destructive/10 text-destructive",
};

export default function DashboardPage() {
  return (
    <>
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {stats.map((s) => (
          <Card key={s.title}>
            <CardHeader>
              <div className="flex items-center justify-between">
                <CardDescription>{s.title}</CardDescription>
                <s.icon className="size-4 text-muted-foreground" />
              </div>
              <CardTitle className="pt-1 text-2xl">{s.value}</CardTitle>
            </CardHeader>
            <CardContent className="text-xs text-muted-foreground">
              <span className="font-medium text-primary">{s.change}</span> نسبت به ماه قبل
            </CardContent>
          </Card>
        ))}
      </div>

      <Card>
        <CardHeader>
          <CardTitle>آخرین سفارش‌ها</CardTitle>
          <CardDescription>پنج سفارش اخیر ثبت‌شده در فروشگاه</CardDescription>
        </CardHeader>
        <CardContent className="overflow-x-auto">
          <table className="w-full text-sm">
            <thead className="text-muted-foreground">
              <tr className="border-b text-start">
                <th className="py-2 text-start font-medium">شماره</th>
                <th className="py-2 text-start font-medium">مشتری</th>
                <th className="py-2 text-start font-medium">مبلغ (تومان)</th>
                <th className="py-2 text-start font-medium">وضعیت</th>
              </tr>
            </thead>
            <tbody>
              {orders.map((o) => (
                <tr key={o.id} className="border-b last:border-0">
                  <td className="py-3">{o.id}</td>
                  <td className="py-3">{o.customer}</td>
                  <td className="py-3">{fa.format(o.amount)}</td>
                  <td className="py-3">
                    <span className={`rounded-full px-2 py-0.5 text-xs ${statusStyle[o.status]}`}>
                      {o.status}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </CardContent>
      </Card>
    </>
  );
}
