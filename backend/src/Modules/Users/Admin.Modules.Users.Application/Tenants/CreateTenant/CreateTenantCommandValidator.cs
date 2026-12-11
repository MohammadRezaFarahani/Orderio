using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Tenants;
using FluentValidation;

namespace Admin.Modules.Users.Application.Tenants;

internal sealed class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50)
            .Matches("^[a-z0-9]([a-z0-9-]*[a-z0-9])?$")
                .WithMessage("{PropertyName} فقط می‌تواند شامل حروف کوچک انگلیسی، عدد و خط تیره باشد و نباید با خط تیره شروع یا تمام شود.")
            .NotEqual(Tenant.SystemCode).WithMessage("این کد رزرو شده است.")
            .WithName("کد سازمان");

        RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithName("نام سازمان");
        RuleFor(x => x.AdminEmail).NotEmpty().EmailAddress().MaximumLength(256).WithName("ایمیل مدیر");
        RuleFor(x => x.AdminPassword).MustBeValidPassword().WithName("رمز عبور مدیر");
        RuleFor(x => x.AdminFirstName).NotEmpty().MaximumLength(100).WithName("نام مدیر");
        RuleFor(x => x.AdminLastName).NotEmpty().MaximumLength(100).WithName("نام خانوادگی مدیر");
    }
}
