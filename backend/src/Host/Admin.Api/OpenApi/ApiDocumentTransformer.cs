using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Admin.Api.OpenApi;

/// <summary>Document-level metadata: title/description, tags, JWT bearer scheme and the optional X-Tenant header.</summary>
internal sealed class ApiDocumentTransformer(IAuthenticationSchemeProvider schemeProvider) : IOpenApiDocumentTransformer
{
    private const string Description = """
        API مدیریت کاربران (چند-tenant) برای پنل ادمین.

        ## شروع سریع
        1. `POST /api/v1/auth/login` را با هدر `X-Tenant` صدا بزنید (مثلاً `default`). خروجی شامل `accessToken` و `refreshToken` است.
        2. دکمه‌ی **Authorize** را بزنید و `accessToken` را وارد کنید.
        3. وقتی توکن منقضی شد (۱۵ دقیقه)، `POST /api/v1/auth/refresh` را با `refreshToken` صدا بزنید. هدر `X-Tenant` لازم نیست.

        ## چند-tenant
        هر کاربر عضو یک tenant (سازمان) است و فقط داده‌های همان tenant را می‌بیند.
        - `login` و `register`: tenant با هدر **`X-Tenant`** مشخص می‌شود.
        - بقیه‌ی درخواست‌ها: tenant از داخل توکن خوانده می‌شود و هدر نادیده گرفته می‌شود.

        ## نقش‌ها
        | نقش | دسترسی |
        |---|---|
        | `User` | فقط پروفایل خودش |
        | `Admin` | مدیریت کاربران tenant خودش |
        | `SuperAdmin` | ساخت و مشاهده‌ی tenant ها (tenant سیستمی `system`) |

        ## قالب خطاها
        همه‌ی خطاها به‌صورت [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) هستند و فیلد `code` دارند.
        برای خطای اعتبارسنجی (`400`) آرایه‌ی `errors` هم می‌آید؛ هر عضو آن `code` (نام فیلد) و `description` (پیام فارسی) دارد.
        درخواست‌های `login/register/refresh/logout` در هر دقیقه برای هر IP حداکثر ۱۰ بار مجازند (`429`).
        """;

    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Admin API",
            Version = "v1",
            Description = Description,
        };

        document.Tags = new HashSet<OpenApiTag>
        {
            new() { Name = "Auth", Description = "ثبت‌نام، ورود و مدیریت توکن‌ها" },
            new() { Name = "Users", Description = "پروفایل کاربر جاری و مدیریت کاربران tenant (نیازمند نقش Admin)" },
            new() { Name = "Tenants", Description = "مدیریت tenant ها (فقط SuperAdmin)" },
        };

        var schemes = await schemeProvider.GetAllSchemesAsync();
        var hasBearer = schemes.Any(s => s.Name == "Bearer");

        if (hasBearer)
        {
            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "توکنی که از `/api/v1/auth/login` گرفته‌اید (بدون کلمه‌ی Bearer).",
            };
        }

        foreach (var operation in document.Paths.Values.SelectMany(p => p.Operations ?? []).Select(o => o.Value))
        {
            operation.Parameters ??= [];
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "X-Tenant",
                In = ParameterLocation.Header,
                Required = false,
                Description = "کد tenant. برای login/register الزامی است؛ در درخواست‌های احراز هویت‌شده نادیده گرفته می‌شود.",
                Schema = new OpenApiSchema { Type = JsonSchemaType.String },
            });

            if (hasBearer)
            {
                operation.Security ??= [];
                operation.Security.Add(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
                });
            }
        }
    }
}
