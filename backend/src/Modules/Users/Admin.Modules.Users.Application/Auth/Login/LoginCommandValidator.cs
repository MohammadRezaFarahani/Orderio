using FluentValidation;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithName("ایمیل");
        RuleFor(x => x.Password).NotEmpty().WithName("رمز عبور");
    }
}
