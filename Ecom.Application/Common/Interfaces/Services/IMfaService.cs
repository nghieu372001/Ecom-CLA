

using Ecom.Application.Common.Results;
using Ecom.Domain.Entities;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Services;

public interface IMfaService
{
    QrCodeResult GenerateQrCode(string email);
    bool VerifyMfaCode(string secretKey, string code);
    string GenerateMfaToken(string email);
    string GetUserEmailFromMfaToken(string mfaToken);
    Task<ErrorOr<Success>> SetTwoFactorEnabledAsync(AppUser user, bool enableTwoFactor, CancellationToken cancellationToken = default);
    Task<bool> GetTwoFactorEnabledAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> SetAuthenticationTokenAsync(AppUser user, string secret, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> RemoveAuthenticationTokenAsync(AppUser user, CancellationToken cancellationToken = default);
}