

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Ecom.Infrastructure.Identity.Options;
using ErrorOr;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OtpNet;

namespace Ecom.Infrastructure.Identity.Services;

public class MfaService : IMfaService
{
    private readonly SymmetricSecurityKey _mfaKey;
    private readonly MfaSettings _mfaSettings;
    private readonly UserManager<AppUser> _userManager;
    public MfaService(IOptions<MfaSettings> mfaOptions, UserManager<AppUser> userManager)
    {
        _mfaSettings = mfaOptions.Value;
        _mfaKey = new SymmetricSecurityKey(Convert.FromBase64String(_mfaSettings.Secret));
        _userManager = userManager;
    }
    public string GenerateMfaToken(string email)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Email, email),
        };

        var creds = new SigningCredentials(_mfaKey, SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_mfaSettings.TokenExpiresInMinutes),
            SigningCredentials = creds,
            Issuer = _mfaSettings.Issuer
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);

    }

    public QrCodeResult GenerateQrCode(string email)
    {
        var key = KeyGeneration.GenerateRandomKey();
        string secret = Base32Encoding.ToString(key);
        string issuer = _mfaSettings.Issuer;
        string uri = $"otpauth://totp/{issuer}:{email}?secret={secret}&issuer={issuer}&digits=6";

        return new QrCodeResult(secret, uri);
    }

    public string GetUserEmailFromMfaToken(string mfaToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        tokenHandler.ValidateToken(mfaToken, new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _mfaKey,
            ValidateIssuer = true,
            ValidIssuer = _mfaSettings.Issuer,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero,
        }, out SecurityToken validatedToken);

        var token = (JwtSecurityToken)validatedToken;
        return token.Claims.First(x => x.Type == JwtRegisteredClaimNames.Email)?.Value!;
    }

    public bool VerifyMfaCode(string secretKey, string code)
    {
        var totp = new Totp(Base32Encoding.ToBytes(secretKey));
        //Kiểm tra xem mã code người dùng nhập vào có khớp với mã được sinh ra từ secret key hay không
        return totp.VerifyTotp(code, out _, new VerificationWindow(1, 1));
    }

    public async Task<ErrorOr<Success>> SetTwoFactorEnabledAsync(AppUser user, bool enableTwoFactor, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.SetTwoFactorEnabledAsync(user, enableTwoFactor);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<bool> GetTwoFactorEnabledAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        return await _userManager.GetTwoFactorEnabledAsync(user);
    }

    public async Task<ErrorOr<Success>> SetAuthenticationTokenAsync(AppUser user, string secret, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.SetAuthenticationTokenAsync(user, "", TokenPurpose.Mfas.ToString(), secret);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<ErrorOr<Success>> RemoveAuthenticationTokenAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.RemoveAuthenticationTokenAsync(user, "", TokenPurpose.Mfas.ToString());
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }
}