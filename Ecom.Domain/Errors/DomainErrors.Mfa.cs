
using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class Mfa
    {
        public static Error OtpInvalid => Error.Unauthorized(
            code: "Mfa.OtpInvalid",
            description: "MFA OTP is invalid"
        );

        public static Error AlreadyEnabled => Error.Conflict(
            code: "Mfa.AlreadyEnabled",
            description: "MFA is already enabled for this user"
        );

        public static Error NotEnabled => Error.Conflict(
            code: "Mfa.NotEnabled",
            description: "MFA is not enabled for this user"
        );
    }
}