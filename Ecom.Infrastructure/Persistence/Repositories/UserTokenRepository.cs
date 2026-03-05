

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Persistence.Repositories
{
    public class UserTokenRepository : IUserTokenRepository
    {
        private readonly ApplicationDbContext _context;

        public UserTokenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AppUserToken?> FindVerificationCodeAsync(int userId, TokenPurpose type, CancellationToken ct = default)
        {
            return await _context.UserTokens.FirstOrDefaultAsync(t => t.UserId == userId && t.Name == type.ToString(), ct);
        }

        public void Add(AppUserToken token)
        {
            _context.UserTokens.Add(token);
        }

        public void Remove(AppUserToken token)
        {
            _context.UserTokens.Remove(token);
        }
    }
}