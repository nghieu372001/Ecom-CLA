

using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class Authorization
    {
        public static Error InsufficientPermissions => Error.Forbidden(
            code: "Authorization.InsufficientPermissions",
            description: "User does not have required permissions"
        );
    }
}