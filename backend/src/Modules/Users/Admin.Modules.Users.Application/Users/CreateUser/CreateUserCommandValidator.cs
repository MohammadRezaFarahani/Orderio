using Admin.Modules.Users.Application.Abstractions;
using FluentValidation;

namespace Admin.Modules.Users.Application.Users;

internal sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256).WithName("ایمیل");
        RuleFor(x => x.Password).MustBeValidPassword().WithName("رمز عبور");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithName("نام");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithName("نام خانوادگی");
        RuleFor(x => x.Roles).MustBeKnownRoles().WithName("نقش‌ها");
    }
}
