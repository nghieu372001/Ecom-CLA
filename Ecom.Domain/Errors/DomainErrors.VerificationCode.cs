

using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class VerificationCode
    {
        //Verification Code
        public static Error Invalid => Error.Validation(
            code: "VerificationCode.Invalid",
            description: "The verification code is invalid"
        );
        public static Error Expired => Error.Validation(
            code: "VerificationCode.Expired",
            description: "The verification code has expired"
        );
        public static Error InvalidType => Error.Validation(
            code: "VerificationCode.InvalidType",
            description: "Invalid verification code type"
        );
    }
}