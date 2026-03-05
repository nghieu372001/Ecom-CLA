
using Ecom.Application.Common.Interfaces.Services;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;

namespace Ecom.Infrastructure.RedisCache.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _db;
    private const string BlacklistPrefix = "blacklist:";

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task SetAsync(string key, string value, TimeSpan expiry, CancellationToken ct = default)
    {
        await _db.StringSetAsync(key, value, expiry);
    }

    public async Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        var value = await _db.StringGetAsync(key);
        return value.IsNullOrEmpty ? null : value.ToString();
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        await _db.KeyDeleteAsync(key);
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken ct = default)
    {
        return await _db.KeyExistsAsync(key);
    }

    public async Task BlacklistTokenAsync(string accessToken, CancellationToken ct = default)
    {
        // Đọc expiry từ chính AT thay vì set cứng
        var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);
        var expiry = jwtToken.ValidTo - DateTime.UtcNow;

        // Chỉ blacklist nếu AT vẫn còn hạn
        if (expiry > TimeSpan.Zero)
        {
            await _db.StringSetAsync($"{BlacklistPrefix}{accessToken}", "revoked", expiry);
        }
    }

    public async Task<bool> IsTokenBlacklistedAsync(string accessToken, CancellationToken ct = default)
    {
        return await _db.KeyExistsAsync($"{BlacklistPrefix}{accessToken}");
    }
}