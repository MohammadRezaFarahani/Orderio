using FluentValidation;

namespace Admin.Modules.Users.Application.Users;

internal sealed class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithName("نام");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithName("نام خانوادگی");
    }
}
