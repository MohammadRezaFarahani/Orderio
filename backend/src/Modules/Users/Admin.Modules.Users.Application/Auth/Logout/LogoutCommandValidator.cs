using FluentValidation;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator() => RuleFor(x => x.RefreshToken).NotEmpty().WithName("توکن نوسازی");
}
