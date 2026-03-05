

namespace Ecom.Infrastructure.Identity.Options
{
    public class OtpSettings
    {
        public const string SectionName = "OtpSettings";
        public int Length { get; init; }
        public int ExpiresInMinutes { get; init; }
    }
}