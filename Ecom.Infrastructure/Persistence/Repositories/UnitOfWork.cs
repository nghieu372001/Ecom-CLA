

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Ecom.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;

        private UserRepository? _users;
        private RoleRepository? _roles;
        private UserTokenRepository? _userTokens;
        private RefreshTokenRepository? _refreshTokens;
        private DeviceRepository? _devices;

        public UnitOfWork(ApplicationDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public IUserRepository Users => _users ??= new UserRepository(_context, _userManager);
        public IRoleRepository Roles => _roles ??= new RoleRepository(_context, _roleManager);
        public IUserTokenRepository VerificationCodes => _userTokens ??= new UserTokenRepository(_context);
        public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
        public IDeviceRepository Devices => _devices ??= new DeviceRepository(_context);

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _context.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _context.Database.RollbackTransactionAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}