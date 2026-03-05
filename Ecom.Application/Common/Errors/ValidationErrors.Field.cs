

namespace Ecom.Application.Common.Errors
{
    public static partial class ValidationErrors
    {
        public static class Email
        {
            private const string Prefix = "Validation." + nameof(Email);

            public static class Codes
            {
                public const string Required = Prefix + ".Required";
                public const string InvalidFormat = Prefix + ".InvalidFormat";
            }

            public static class Messages
            {
                public const string Required = "Email is required";
                public const string InvalidFormat = "Invalid email format";
            }
        }

        public static class Password
        {
            private const string Prefix = "Validation." + nameof(Password);

            public static class Codes
            {
                public const string Required = Prefix + ".Required";
                public const string TooShort = Prefix + ".TooShort";
            }

            public static class Messages
            {
                public const string Required = "Password is required";
                public const string TooShort = "Password is too short";
            }
        }

        public static class Code
        {
            private const string Prefix = "Validation." + nameof(Code);

            public static class Codes
            {
                public const string Required = Prefix + ".Required";
            }

            public static class Messages
            {
                public const string Required = "Verification code is required";
            }
        }
    }
}