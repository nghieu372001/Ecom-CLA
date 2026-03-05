
using Ecom.Domain.Entities;

namespace Ecom.Application.Common.Interfaces.Persistence
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
        Task<List<RefreshToken>> GetActiveTokensAsync(int userId, Guid deviceId, CancellationToken cancellationToken = default);
        Task RevokeAllByUserIdAsync(int userId, Guid deviceId, string revokedByToken, CancellationToken ct = default);
        Task DeleteRevokedTokensAsync(CancellationToken ct = default);

        void Add(RefreshToken refreshToken);
        void Update(RefreshToken refreshToken);
        void Remove(RefreshToken refreshToken);
    }
}