/** Persian texts for the backend's stable error codes (the backend messages are English). */
const byCode: Record<string, string> = {
  "Users.InvalidCredentials": "ایمیل یا رمز عبور اشتباه است.",
  "Users.Inactive": "این حساب غیرفعال شده است. با مدیر سازمان تماس بگیرید.",
  "Users.LockedOut": "حساب شما به‌دلیل تلاش‌های ناموفق متعدد موقتاً قفل شده است. ۱۵ دقیقه دیگر دوباره تلاش کنید.",
  "Users.EmailAlreadyExists": "کاربری با این ایمیل قبلاً ثبت شده است.",
  "Users.NotFound": "کاربر پیدا نشد.",
  "Users.CannotModifySelf": "این عملیات را نمی‌توانید روی حساب خودتان انجام دهید.",
  "Users.IncorrectPassword": "رمز عبور فعلی اشتباه است.",
  "Users.InvalidRole": "نقش‌های انتخاب‌شده معتبر نیستند.",
  "Tenants.Required": "کد سازمان را وارد کنید.",
  "Tenants.NotFound": "سازمانی با این کد پیدا نشد یا غیرفعال است.",
  "Tenants.CodeAlreadyExists": "سازمانی با این کد قبلاً ثبت شده است.",
};

const byStatus: Record<number, string> = {
  0: "ارتباط با سرور برقرار نشد. اتصال شبکه یا آدرس API را بررسی کنید.",
  400: "اطلاعات واردشده معتبر نیست.",
  401: "نشست شما منقضی شده است. دوباره وارد شوید.",
  403: "شما اجازه‌ی انجام این عملیات را ندارید.",
  404: "مورد درخواستی پیدا نشد.",
  409: "این مورد قبلاً ثبت شده است.",
  429: "تعداد درخواست‌ها زیاد است. کمی بعد دوباره تلاش کنید.",
};

export function messageFor(status: number, code?: string): string {
  if (code && byCode[code]) return byCode[code];
  if (byStatus[status]) return byStatus[status];
  return status >= 500
    ? "خطایی در سرور رخ داد. کمی بعد دوباره تلاش کنید."
    : "درخواست انجام نشد.";
}
