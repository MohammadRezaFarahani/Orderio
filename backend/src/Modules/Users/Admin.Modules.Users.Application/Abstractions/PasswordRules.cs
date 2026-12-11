using FluentValidation;

namespace Admin.Modules.Users.Application.Abstractions;

internal static class PasswordRules
{
    /// <summary>Keep in sync with the Identity password options in the infrastructure layer.</summary>
    public static IRuleBuilderOptions<T, string> MustBeValidPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty()
            .MinimumLength(8).WithMessage("{PropertyName} باید حداقل {MinLength} کاراکتر باشد.")
            .MaximumLength(128)
            .Matches("[A-Z]").WithMessage("{PropertyName} باید حداقل یک حرف بزرگ انگلیسی داشته باشد.")
            .Matches("[a-z]").WithMessage("{PropertyName} باید حداقل یک حرف کوچک انگلیسی داشته باشد.")
            .Matches("[0-9]").WithMessage("{PropertyName} باید حداقل یک عدد داشته باشد.");
}
