namespace SocialDBViewer.Domain.Exceptions;

using SocialDBViewer.Domain.Common;

public static class UserErrors
{
    public static Error NotFound(string userName)
        => Error.NotFound(
            "User.NotFound",
            $"User '{userName}' not found");

    public static Error InvalidName(string fieldName, string attemptedValue, string reason)
        => Error.Validation(
            "User.InvalidName",
            $"{fieldName} '{attemptedValue}' is invalid: {reason}");

    public static Error InvalidBirthDate(DateTime date)
        => Error.Validation(
            "User.InvalidBirthDate",
            $"Birth date {date:yyyy-MM-dd} is invalid. User must be between 5 and 120 years old");
}
