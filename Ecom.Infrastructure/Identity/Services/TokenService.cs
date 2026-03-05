
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Entities;
using Ecom.Infrastructure.Identity.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Ecom.Infrastructure.Identity.Services;

public class TokenService : ITokenService
{
    private readonly IUserManagementService _userManagerService;
    private readonly SymmetricSecurityKey _jwtKey;
    private readonly JwtSettings _jwtSettings;
    private readonly RefreshTokenSettings _refreshTokenSettings;


    public TokenService(IUserManagementService userManagerService, IOptions<JwtSettings> jwtOptions, IOptions<RefreshTokenSettings> refreshTokenOptions)
    {
        _userManagerService = userManagerService;
        _jwtSettings = jwtOptions.Value;
        _refreshTokenSettings = refreshTokenOptions.Value;
        _jwtKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));

    }

    public async Task<string> GenerateAccessTokenAsync(AppUser user)
    {
        var userClaims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
        };

        // Adding roles to the claims
        var roles = await _userManagerService.GetRolesAsync(user);
        userClaims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var credentials = new SigningCredentials(_jwtKey, SecurityAlgorithms.HmacSha512Signature);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(userClaims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes),
            SigningCredentials = credentials,
            Issuer = _jwtSettings.Issuer,
        };

        var tokenHander = new JwtSecurityTokenHandler();
        var jwt = tokenHander.CreateToken(tokenDescriptor);
        return tokenHander.WriteToken(jwt);
    }


    public RefreshToken GenerateRefreshToken(AppUser user)
    {
        var token = new byte[32];
        using var randomNumberGenerator = RandomNumberGenerator.Create();
        randomNumberGenerator.GetBytes(token);

        var refreshToken = new RefreshToken()
        {
            Token = Convert.ToBase64String(token),
            UserId = user.Id,
            IsRevoked = false,
            RevokedAt = null,
            ReplacedByToken = string.Empty,
            ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenSettings.ExpiresInDays)
        };

        return refreshToken;
    }

}
