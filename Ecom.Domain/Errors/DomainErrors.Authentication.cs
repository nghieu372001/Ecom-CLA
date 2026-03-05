

using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class Authentication
    {
        public static Error InvalidCredentials => Error.Unauthorized(
            code: "Authentication.InvalidCredentials",
            description: "Invalid username or password"
        );

        public static Error LockedOut(DateTime unlockTime) => Error.Conflict(
            code: "Authentication.LockedOut",
            description: $"User account is locked until {unlockTime:yyyy-MM-dd HH:mm:ss} UTC due to multiple failed login attempts."
        );

        public static Error InvalidPassword(int remainingAttempts) => Error.Conflict(
            code: "Authentication.InvalidPassword",
            description: $"Invalid password. You have {remainingAttempts} remaining attempt(s).",
            metadata: new Dictionary<string, object> { ["remainingAttempts"] = remainingAttempts }
        );
    }
}