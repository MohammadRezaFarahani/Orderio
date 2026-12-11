using Admin.Modules.Users.Application.Abstractions;
using FluentValidation;

namespace Admin.Modules.Users.Application.Users;

internal sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithName("رمز عبور فعلی");

        RuleFor(x => x.NewPassword)
            .MustBeValidPassword()
            .NotEqual(x => x.CurrentPassword).WithMessage("رمز عبور جدید باید با رمز عبور فعلی متفاوت باشد.")
            .WithName("رمز عبور جدید");
    }
}
