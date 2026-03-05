

namespace Ecom.Infrastructure.Identity.Options
{
    public class MfaSettings
    {
        public const string SectionName = "MFA";
        public string Secret { get; set; } = string.Empty;
        public int TokenExpiresInMinutes { get; set; }
        public string Issuer { get; set; } = string.Empty;
    }
}