using Admin.BuildingBlocks.Domain;

namespace Admin.Modules.Users.Domain.Users;

public static class UserErrors
{
    public static readonly Error NotFound = Error.NotFound("Users.NotFound", "The user was not found.");

    public static readonly Error EmailAlreadyExists = Error.Conflict("Users.EmailAlreadyExists", "A user with this email already exists.");

    public static readonly Error InvalidCredentials = Error.Unauthorized("Users.InvalidCredentials", "The email or password is incorrect.");

    public static readonly Error Inactive = Error.Forbidden("Users.Inactive", "This account is disabled.");

    public static readonly Error LockedOut = Error.Forbidden("Users.LockedOut", "This account is temporarily locked. Try again later.");

    public static readonly Error CannotModifySelf = Error.Forbidden("Users.CannotModifySelf", "You cannot perform this action on your own account.");

    public static readonly Error InvalidRole = Error.Validation("Users.InvalidRole", "One or more roles are invalid.");

    public static readonly Error IncorrectPassword = Error.Validation("Users.IncorrectPassword", "The current password is incorrect.");
}
