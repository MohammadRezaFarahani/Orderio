using Admin.Modules.Users.Application.Abstractions;
using FluentValidation;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256).WithName("ایمیل");
        RuleFor(x => x.Password).MustBeValidPassword().WithName("رمز عبور");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithName("نام");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithName("نام خانوادگی");
    }
}
