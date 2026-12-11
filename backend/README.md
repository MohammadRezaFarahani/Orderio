# Admin Backend

ASP.NET Core (.NET 10) · **Modular Monolith** · **Clean Architecture** · **Multi-tenant** · EF Core (SQL Server **یا** PostgreSQL)

## ساختار

```
backend/
├─ src/
│  ├─ BuildingBlocks/            ← کد مشترک بین ماژول‌ها (بدون منطق کسب‌وکار)
│  │  ├─ …Domain                 Entity, Result/Error, DomainEvent, ITenantEntity
│  │  ├─ …Application            CQRS (ISender + behaviors), PagedList, abstraction ها (ITenantContext, …)
│  │  ├─ …Infrastructure         انتخاب provider دیتابیس, TenantContext, interceptor ها
│  │  └─ …Presentation           IEndpoint, ApiResults (Result→ProblemDetails), TenantResolutionMiddleware
│  ├─ Modules/
│  │  └─ Users/                  ← هر ماژول = ۴ لایه
│  │     ├─ …Domain              User, Role, Tenant, RefreshToken, خطاها      (به هیچ‌چیز وابسته نیست)
│  │     ├─ …Application         Use case ها (هر use case یک پوشه: Command/Query + Validator + Handler، هر کلاس یک فایل) و پورت‌ها
│  │     ├─ …Infrastructure      DbContext, Identity, JWT, Repository ها, Seeder
│  │     └─ …Presentation        Minimal API endpoint ها
│  ├─ Migrations/
│  │  ├─ Admin.Migrations.SqlServer      migration های SQL Server
│  │  └─ Admin.Migrations.PostgreSql     migration های PostgreSQL
│  └─ Host/Admin.Api             ← composition root (Program.cs, appsettings)
├─ tests/
│  ├─ Admin.ArchitectureTests    قوانین وابستگی لایه‌ها و ایزولاسیون ماژول‌ها (NetArchTest)
│  └─ Admin.Modules.Users.UnitTests
├─ scripts/migrations.ps1        مدیریت migration برای هر دو دیتابیس
└─ docker-compose.yml            PostgreSQL محلی
```

قانون وابستگی: `Domain ← Application ← Infrastructure/Presentation ← Host`. تست‌های معماری این را روی هر build چک می‌کنند.

## اجرا

```powershell
cd backend
dotnet run --project src/Host/Admin.Api          # http://localhost:5080  ·  مستندات: /scalar  ·  سلامت: /health/ui
dotnet test
```

در Development به‌صورت پیش‌فرض به **LocalDB** (`(localdb)\MSSQLLocalDB`, دیتابیس `AdminDb`) وصل می‌شود، migration ها را اعمال می‌کند و seed انجام می‌دهد.

### سوییچ بین LocalDB و PostgreSQL

فقط یک تنظیم: `Database:Provider` (`SqlServer` | `PostgreSql`).

```powershell
docker compose up -d                              # PostgreSQL محلی
$env:Database__Provider = "PostgreSql"
dotnet run --project src/Host/Admin.Api
```

Connection string ها در `appsettings.Development.json` (`Database:ConnectionStrings:SqlServer|PostgreSql`) هستند. برای محیط‌های دیگر با env var بدهید: `Database__ConnectionStrings__PostgreSql=...`.

## Multi-tenancy

- یک دیتابیس مشترک؛ هر رکورد tenant-owned ستون `TenantId` دارد و **Global Query Filter** در EF فقط رکوردهای tenant جاری را برمی‌گرداند. حالت پیش‌فرض fail-closed است (بدون tenant هیچ رکوردی دیده نمی‌شود).
- هر کاربر عضو یک tenant است؛ یکتایی Email/UserName به‌صورت `(TenantId, Email)` است.
- تشخیص tenant:
  - درخواست‌های لاگین‌شده: claim `tenant_id` داخل JWT (کلاینت نمی‌تواند عوضش کند).
  - `login` و `register`: هدر `X-Tenant: <code>`.
  - `refresh` و `logout`: نیازی به هدر نیست (tenant از خود refresh token مشخص می‌شود).
- `TenantWriteGuardInterceptor` جلوی ذخیره‌ی رکورد tenant دیگر را می‌گیرد (defence in depth).
- نقش‌ها: `SuperAdmin` (tenant سیستمی `system`، می‌سازد/لیست می‌کند tenant ها را)، `Admin` (فقط کاربران tenant خودش)، `User`.
- برای entity جدید در هر ماژول: `ITenantEntity` را پیاده کنید و `HasQueryFilter(e => e.TenantId == CurrentTenantId)` را مثل `UsersDbContext` اضافه کنید.

## API (`/api/v1`)

| Method | Path | دسترسی |
|---|---|---|
| POST | `/auth/register` · `/auth/login` | عمومی + `X-Tenant` (rate limit: ۱۰ در دقیقه به ازای IP) |
| POST | `/auth/refresh` · `/auth/logout` | عمومی (با refresh token) |
| GET/PUT | `/users/me` · POST `/users/me/change-password` | لاگین‌شده |
| GET/POST | `/users` · GET/PUT/DELETE `/users/{id}` | `Admin` (tenant جاری) |
| GET/POST | `/tenants` | `SuperAdmin` |

خطاها به‌صورت RFC 9457 ProblemDetails (با `code` و برای validation لیست `errors`) برمی‌گردند.
Refresh token ها چرخشی (rotation) هستند و استفاده‌ی دوباره از توکن باطل‌شده کل نشست‌های کاربر را باطل می‌کند. ۵ ورود ناموفق = قفل ۱۵ دقیقه‌ای.

### حساب‌های seed (فقط Development)

| Tenant (`X-Tenant`) | Email | Password | نقش |
|---|---|---|---|
| `system` | `superadmin@system.local` | `SuperAdmin@123` | SuperAdmin |
| `default` | `admin@default.local` | `Admin@12345` | Admin |

## Migration ها

```powershell
./scripts/migrations.ps1 add -Name AddSomething        # برای هر دو provider
./scripts/migrations.ps1 script -Provider PostgreSql   # اسکریپت SQL (برای production) → ./artifacts
./scripts/migrations.ps1 update -Provider SqlServer
```

در production مقدار `Database:ApplyMigrationsOnStartup` را `false` نگه دارید و اسکریپت SQL را اعمال کنید. نقش‌ها (`SuperAdmin/Admin/User`) داخل خود migration seed می‌شوند.

## افزودن ماژول جدید

1. چهار پروژه‌ی `Admin.Modules.<Name>.{Domain,Application,Infrastructure,Presentation}` را مثل `Users` بسازید (و در `Admin.slnx` اضافه کنید).
2. `DbContext` ماژول با schema اختصاصی؛ از `UseConfiguredDatabase(...)` و `GetModuleInterceptors()` استفاده کنید.
3. در `Program.cs` سه خط اضافه کنید: `AddApplication(...)`, `Add<Name>Module(...)`, `AddEndpoints(...)`.
4. migration ها: `DbContext` جدید را به `scripts/migrations.ps1 -Context` بدهید (و `-OutputDir`).
5. ارتباط بین ماژول‌ها فقط از طریق پروژه‌ی `…Contracts` (تست معماری مستقیماً رفرنس‌دادن را رد می‌کند).

## تنظیمات امنیتی (قبل از production)

- `Jwt:SecretKey` (حداقل ۳۲ کاراکتر) را **فقط** از env var / secret store بدهید (`Jwt__SecretKey`). مقدار موجود در `appsettings.Development.json` فقط برای توسعه است.
- `Cors:AllowedOrigins` را با دامنه‌ی فرانت‌اند تنظیم کنید.
- پشت reverse proxy برای rate limit درست، `ForwardedHeaders` را فعال کنید (IP واقعی کلاینت).
- `Seed:Enabled` را در production خاموش نگه دارید.

## نکات محیط توسعه‌ی این ماشین

- `nuget.config` فقط به Nexus شرکت وصل است. آدرس `…/nuget.org-proxy/index.json` در زمان ساخت پروژه `502` می‌داد؛ به همین دلیل از `…/nuget-v3-org-proxy/index.json` استفاده شده.
- اگر `dotnet restore` خطای `CRYPT_E_REVOCATION_OFFLINE` داد، (فقط برای همان ترمینال) `NUGET_CERT_REVOCATION_MODE=offline` را ست کنید یا مشکل دسترسی به CRL را با تیم شبکه حل کنید.

## قرارداد نوشتن Use Case

هر use case یک پوشه دارد و هر کلاس یک فایل جدا:

```
Application/Auth/Register/
├─ RegisterCommand.cs            ← ورودی (record) و نوع خروجی
├─ RegisterCommandValidator.cs   ← قوانین اعتبارسنجی (توسط ValidationBehavior خودکار اجرا می‌شود)
└─ RegisterCommandHandler.cs     ← منطق
```

نام‌گذاری: `<UseCase>Command|Query`, `<…>Validator`, `<…>Handler`. Namespace ها عمداً در سطح feature هستند (`…Application.Auth|Users|Tenants`)، نه پوشه‌ی use case، تا Presentation فقط یک `using` بخواهد. ثبت handler/validator خودکار است (scan)، پس فایل جدید نیاز به هیچ تنظیم دیگری ندارد.

## مستندات API و Health Check

### مستندات (OpenAPI + Scalar)

| آدرس | چیست |
|---|---|
| `/scalar` | مستندات تعاملی: لیست endpoint ها، مدل‌ها، پاسخ‌های خطا و امکان «Try it» (با دکمه‌ی Authorize برای توکن و فیلد `X-Tenant`) |
| `/openapi/v1.json` | فایل OpenAPI خام؛ برای ساخت کلاینت TypeScript/موبایل (مثلاً `npx openapi-typescript http://localhost:5080/openapi/v1.json -o api.d.ts`) |

توضیحات، tag ها و summary ها فارسی‌اند و در `ApiDocumentTransformer` و فایل‌های `*Endpoints.cs` نوشته می‌شوند. برای endpoint جدید فقط `.WithSummary(...)` و `.Produces…(...)` را بگذارید.

### Health check

| Endpoint | دسترسی | کاربرد |
|---|---|---|
| `/health/live` | عمومی | فقط «پروسه بالاست»؛ برای liveness probe. خروجی: `Healthy` |
| `/health/ready` | عمومی | وابستگی‌ها (دیتابیس، …) قابل استفاده‌اند؛ برای readiness probe/load balancer. `503` اگر خراب باشد |
| `/health` | Development: آزاد · غیر از آن: فقط `SuperAdmin` | گزارش کامل JSON: هر وابستگی با وضعیت، زمان پاسخ و جزئیات (provider، نام دیتابیس، تعداد migration های اعمال‌نشده) |
| `/health/ui` | فقط وقتی `DevTools:Enabled` | داشبورد ساده‌ی فارسی که `/health` را هر ۱۰ ثانیه می‌خواند |

وضعیت‌ها: `Healthy` (سالم) · `Degraded` (هشدار؛ مثلاً migration اعمال‌نشده دارد، HTTP 200) · `Unhealthy` (ناسالم، HTTP 503).
جزئیات عمداً روی endpoint های عمومی نیست (نام دیتابیس و … اطلاعات حساس‌اند).

برای افزودن وابستگی جدید (Redis، سرویس بیرونی، …): یک `IHealthCheck` بنویسید و با `AddCheck<T>("name", tags: ["ready"])` ثبت کنید؛ خودکار در `/health` و `/health/ready` می‌آید.

### سوییچ ابزارهای توسعه

`DevTools:Enabled` (پیش‌فرض `false`، در Development برابر `true`) مستندات، Scalar و داشبورد health را روشن می‌کند. در production خاموش نگه دارید یا پشت احراز هویت/شبکه‌ی داخلی ببرید.
