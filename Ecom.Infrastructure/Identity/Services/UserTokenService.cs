using Ecom.Application.Common.Interfaces.Services;
using Ecom.Infrastructure.Identity.Options;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure.Identity.Services;

public class UserTokenService : IUserTokenService
{
    private readonly OtpSettings _otpSettings;

    public UserTokenService(IOptions<OtpSettings> otpOptions)
    {
        _otpSettings = otpOptions.Value;
    }

    public string GenerateUserToken()
    {
        return new Random().Next((int)Math.Pow(10, _otpSettings.Length - 1), (int)Math.Pow(10, _otpSettings.Length)).ToString();
    }

    public DateTime GetExpiryUtc()
    {
        return DateTime.UtcNow.AddMinutes(_otpSettings.ExpiresInMinutes);
    }
}