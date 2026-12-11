using FluentValidation;

namespace Admin.Modules.Users.Application.Auth;

internal sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator() => RuleFor(x => x.RefreshToken).NotEmpty().WithName("توکن نوسازی");
}
