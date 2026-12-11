using FluentValidation;

namespace Admin.Modules.Users.Application.Users;

internal sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithName("نام");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithName("نام خانوادگی");
        RuleFor(x => x.Roles).MustBeKnownRoles().WithName("نقش‌ها");
    }
}
