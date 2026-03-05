

namespace Ecom.Infrastructure.Identity.Options;

public class GoogleAuthSettings
{
    public const string SectionName = "GoogleAuthSettings";
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string RedirectUri { get; set; } = string.Empty;
    public string ClientRedirectUri { get; set; } = string.Empty;
}