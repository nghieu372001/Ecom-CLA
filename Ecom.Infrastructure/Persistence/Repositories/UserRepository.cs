

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Domain.Entities;
using ErrorOr;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        public UserRepository(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<bool> CheckEmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await _userManager.Users.AnyAsync(u => u.Email == email, ct);
        }

        public Task<bool> CheckEmailExistsByOtherUserAsync(string email, int userId, CancellationToken cancellationToken = default)
        {
            return _userManager.Users.AnyAsync(u => u.Email == email && u.Id != userId, cancellationToken);
        }

        public async Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct = default)
        {
            return await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        }
        public async Task<AppUser?> FindByIdAsync(int id, CancellationToken ct = default)
        {
            return await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        }
    }
}