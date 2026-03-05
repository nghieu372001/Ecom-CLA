

namespace Ecom.Infrastructure.Identity.Options
{
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";
        public string Secret { get; init; } = null!;
        public string ClientUrl { get; init; } = null!;
        public int ExpiresInMinutes { get; init; }
        public string Issuer { get; init; } = null!;
        public string Audience { get; init; } = null!;
    }
}