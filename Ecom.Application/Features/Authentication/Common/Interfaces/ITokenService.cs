

using Ecom.Domain.Entities;

namespace Ecom.Application.Features.Authentication.Common.Interfaces;


public interface ITokenService
{
    Task<string> GenerateAccessTokenAsync(AppUser user);
    RefreshToken GenerateRefreshToken(AppUser user);
}
