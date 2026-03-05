
namespace Ecom.Infrastructure.Identity.Options
{
    public class RefreshTokenSettings
    {
        public const string SectionName = "RefreshTokenSettings";
        public int ExpiresInDays { get; set; }
        public string RefreshTokenNameCookie { get; set; } = null!;
    }
}