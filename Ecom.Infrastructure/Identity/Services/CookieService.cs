
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Infrastructure.Identity.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure.Identity.Services;

public class CookieService : ICookieService
{
    private readonly RefreshTokenSettings _refreshTokenSettings;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public CookieService(IHttpContextAccessor httpContextAccessor, IOptions<RefreshTokenSettings> refreshTokenSettings)
    {
        _httpContextAccessor = httpContextAccessor;
        _refreshTokenSettings = refreshTokenSettings.Value;
    }
    public void SetRefreshTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            IsEssential = true,
            Secure = true,
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(_refreshTokenSettings.ExpiresInDays),
            SameSite = SameSiteMode.None
        };

        _httpContextAccessor.HttpContext!.Response.Cookies.Append(
            _refreshTokenSettings.RefreshTokenNameCookie, token, cookieOptions);
    }
    public void RemoveRefreshTokenCookie()
    {
        _httpContextAccessor.HttpContext!.Response.Cookies.Delete(
            _refreshTokenSettings.RefreshTokenNameCookie);
    }

    public string GetRefreshTokenCookieName()
    {
        return _refreshTokenSettings.RefreshTokenNameCookie;
    }

    public string GetRefreshTokenCookie()
    {
        return _httpContextAccessor.HttpContext!.Request.Cookies[_refreshTokenSettings.RefreshTokenNameCookie] ?? "";
    }
}