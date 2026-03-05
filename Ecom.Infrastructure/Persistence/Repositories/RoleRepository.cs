
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Domain.Entities;
using ErrorOr;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<AppRole> _roleManager;
        public RoleRepository(ApplicationDbContext context, RoleManager<AppRole> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }

        public async Task<AppRole?> GetRole(string roleName, CancellationToken ct = default)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.NormalizedName == roleName.ToUpper() && r.DeletedAt == null, ct);
        }
    }
}