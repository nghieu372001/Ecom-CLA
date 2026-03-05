
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Persistence.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ApplicationDbContext _context;
        public RefreshTokenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default)
        {
            return await _context.RefreshTokens.Where(rt => rt.Token == token).FirstOrDefaultAsync(ct);
        }
        public async Task<List<RefreshToken>> GetActiveTokensAsync(int userId, Guid deviceId, CancellationToken ct = default)
        {
            return await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.DeviceId == deviceId && rt.IsRevoked == false && rt.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(rt => rt.CreatedAt)
                .ToListAsync(ct);
        }
        public async Task RevokeAllByUserIdAsync(int userId, Guid deviceId, string replacedByToken, CancellationToken ct = default)
        {
            await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.DeviceId == deviceId && rt.IsRevoked == false)
                .ExecuteUpdateAsync(setter => setter
                    .SetProperty(rt => rt.IsRevoked, true)
                    .SetProperty(rt => rt.RevokedAt, DateTime.UtcNow)
                    .SetProperty(rt => rt.ReplacedByToken, replacedByToken),
                ct);
        }

        public async Task DeleteRevokedTokensAsync(CancellationToken ct = default)
        {
            await _context.RefreshTokens.Where(rt => rt.IsRevoked == true).ExecuteDeleteAsync(ct);
        }

        public void Add(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
        }

        public void Remove(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Remove(refreshToken);
        }

        public void Update(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
        }
    }
}