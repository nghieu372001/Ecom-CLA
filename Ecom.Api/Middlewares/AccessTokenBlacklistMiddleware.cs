using Ecom.Application.Common.Interfaces.Services;

namespace Ecom.Api.Middlewares;

public class AccessTokenBlacklistMiddleware
{
    private readonly RequestDelegate _next;

    public AccessTokenBlacklistMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICacheService cacheService)
    {
        var authHeader = context.Request.Headers["Authorization"].ToString();

        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
        {
            var accessToken = authHeader.Replace("Bearer ", "");

            if (await cacheService.IsTokenBlacklistedAsync(accessToken))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Token has been revoked" });
                return; // ← không cho đi tiếp
            }
        }

        await _next(context); // ← cho đi tiếp vào Controller
    }
}