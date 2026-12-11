using Admin.Modules.Users.Domain;
using FluentValidation;

namespace Admin.Modules.Users.Application.Users;

internal static class RoleRules
{
    public static IRuleBuilderOptions<T, IReadOnlyCollection<string>> MustBeKnownRoles<T>(this IRuleBuilder<T, IReadOnlyCollection<string>> rule) =>
        rule.NotNull()
            .Must(roles => roles.Count > 0).WithMessage("حداقل یک نقش باید انتخاب شود.")
            .Must(roles => roles.All(r => Roles.Assignable.Contains(r)))
            .WithMessage("{PropertyName} باید از این موارد باشند: " + string.Join("، ", Roles.Assignable) + ".");
}
