

namespace Ecom.Application.Common.Interfaces.Services;

public interface ICacheService
{
    // Lưu value với TTL
    Task SetAsync(string key, string value, TimeSpan expiry, CancellationToken ct = default);

    // Lấy value theo key
    Task<string?> GetAsync(string key, CancellationToken ct = default);

    // Xóa key
    Task RemoveAsync(string key, CancellationToken ct = default);

    // Kiểm tra key có tồn tại không
    Task<bool> ExistsAsync(string key, CancellationToken ct = default);

    // Blacklist AT (dùng cho logout)
    Task BlacklistTokenAsync(string accessToken, CancellationToken ct = default);

    // Kiểm tra AT có trong blacklist không (dùng trong middleware)
    Task<bool> IsTokenBlacklistedAsync(string accessToken, CancellationToken ct = default);
}