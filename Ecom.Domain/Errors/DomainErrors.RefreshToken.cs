

using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class RefreshToken
    {
        public static Error Invalid => Error.Unauthorized(
            code: "RefreshToken.Invalid",
            description: "Refresh token is invalid"
        );

        public static Error Expired => Error.Unauthorized(
            code: "RefreshToken.Expired",
            description: "Refresh token has expired"
        );

        public static Error ReuseDetected => Error.Unauthorized(
            code: "RefreshToken.ReuseDetected",
            description: "Refresh token reuse detected. All tokens from the same device have been revoked."
        );

    }
}