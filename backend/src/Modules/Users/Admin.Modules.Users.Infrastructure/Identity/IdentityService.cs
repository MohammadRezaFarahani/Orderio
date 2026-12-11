using Admin.BuildingBlocks.Domain;
using Admin.Modules.Users.Application.Abstractions;
using Admin.Modules.Users.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace Admin.Modules.Users.Infrastructure.Identity;

internal sealed class IdentityService(UserManager<User> userManager) : IIdentityService
{
    public async Task<Result> CreateAsync(User user, string password, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default)
    {
        var created = await userManager.CreateAsync(user, password);
        if (!created.Succeeded)
        {
            return Result.Failure(ToError(created));
        }

        var rolesAdded = await userManager.AddToRolesAsync(user, roles);
        if (!rolesAdded.Succeeded)
        {
            // Don't leave a user without roles behind.
            await userManager.DeleteAsync(user);
            return Result.Failure(ToError(rolesAdded));
        }

        return Result.Success();
    }

    public async Task<Result<User>> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        // The user lookup is tenant-scoped by the DbContext query filter.
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Result.Failure<User>(UserErrors.InvalidCredentials);
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            return Result.Failure<User>(UserErrors.LockedOut);
        }

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            await userManager.AccessFailedAsync(user);
            return Result.Failure<User>(UserErrors.InvalidCredentials);
        }

        // Checked after the password so a disabled account isn't revealed to someone who doesn't know it.
        if (!user.IsActive)
        {
            return Result.Failure<User>(UserErrors.Inactive);
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return user;
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(User user, CancellationToken cancellationToken = default) =>
        (await userManager.GetRolesAsync(user)).ToList();

    public async Task<Result> SetRolesAsync(User user, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default)
    {
        var current = await userManager.GetRolesAsync(user);

        var toRemove = current.Except(roles).ToArray();
        var toAdd = roles.Except(current).ToArray();

        if (toRemove.Length > 0)
        {
            var removed = await userManager.RemoveFromRolesAsync(user, toRemove);
            if (!removed.Succeeded)
            {
                return Result.Failure(ToError(removed));
            }
        }

        if (toAdd.Length > 0)
        {
            var added = await userManager.AddToRolesAsync(user, toAdd);
            if (!added.Succeeded)
            {
                return Result.Failure(ToError(added));
            }
        }

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(User user, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (result.Succeeded)
        {
            return Result.Success();
        }

        return result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
            ? Result.Failure(UserErrors.IncorrectPassword)
            : Result.Failure(ToError(result));
    }

    private static Error ToError(IdentityResult result)
    {
        var codes = result.Errors.Select(e => e.Code).ToHashSet();
        if (codes.Contains(nameof(IdentityErrorDescriber.DuplicateEmail)) || codes.Contains(nameof(IdentityErrorDescriber.DuplicateUserName)))
        {
            return UserErrors.EmailAlreadyExists;
        }

        return new ValidationError(result.Errors.Select(e => Error.Validation(e.Code, e.Description)).ToArray());
    }
}
