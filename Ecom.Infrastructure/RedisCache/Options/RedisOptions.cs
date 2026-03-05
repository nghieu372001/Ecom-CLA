

namespace Ecom.Infrastructure.RedisCache.Options;

public class RedisOptions
{
    public const string SectionName = "RedisOptions";
    public string ConnectionString { get; set; } = string.Empty;
    public int AccessTokenBlacklistTtlMinutes { get; set; } = 10; // Mặc định blacklist AT trong 10 phút    
}