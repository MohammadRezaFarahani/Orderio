using FluentValidation;

namespace Admin.Modules.Users.Application.Users;

internal sealed class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithName("شماره صفحه");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithName("تعداد در صفحه");
    }
}
