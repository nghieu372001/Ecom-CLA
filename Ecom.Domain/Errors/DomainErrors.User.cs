

using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class User
    {
        //User
        public static Error NotFound => Error.NotFound(
            code: "User.NotFound",
            description: "User not found"
        );

        public static Error Inactive => Error.Forbidden(
            code: "User.Inactive",
            description: "User is inactive"
        );

        public static Error FailedToCreate => Error.Failure(
            code: "User.FailedToCreate",
            description: "Failed to create user"
        );

        //Email
        public static Error EmailAlreadyExists => Error.Conflict(
            code: "User.EmailAlreadyExists",
            description: "Email is already registered"
        );

        public static Error EmailNotFound => Error.NotFound(
            code: "User.EmailNotFound",
            description: "Email not found"
        );

        public static Error EmailNotConfirmed => Error.Unauthorized(
            code: "User.EmailNotConfirmed",
            description: "Email has not been confirmed"
        );

        public static Error EmailAlreadyConfirmed => Error.Conflict(
            code: "User.EmailAlreadyConfirmed",
            description: "Email has already been confirmed"
        );
    }
}
