
namespace Ecom.Application.Common.Interfaces.Services;

public interface ICookieService
{
    void SetRefreshTokenCookie(string token);
    void RemoveRefreshTokenCookie();
    string GetRefreshTokenCookie();
    string GetRefreshTokenCookieName();
}