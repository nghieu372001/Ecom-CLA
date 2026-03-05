

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Persistence.Repositories
{
    public class DeviceRepository : IDeviceRepository
    {

        private readonly ApplicationDbContext _context;
        public DeviceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Device?> FindDeviceAsync(int userId, string userAgent, string ip, CancellationToken cancellationToken = default)
        {
            return await _context.Devices.FirstOrDefaultAsync(d =>
                d.UserId == userId &&
                d.UserAgent == userAgent &&
                d.Ip == ip
            , cancellationToken);
        }

        public async Task<IEnumerable<Device>> FindUserDevicesAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Devices.Where(d => d.UserId == userId).ToListAsync(cancellationToken);
        }

        public void Add(Device device)
        {
            _context.Devices.Add(device);
        }

        public void Remove(Device device)
        {
            _context.Devices.Remove(device);
        }

        public void Update(Device device)
        {
            _context.Devices.Update(device);
        }

        public async Task UpdateLastActiveAsync(Guid deviceId, CancellationToken cancellationToken = default)
        {
            await _context.Devices
            .Where(d => d.Id == deviceId)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.LastActive, DateTime.UtcNow), cancellationToken);
        }
        public async Task SetInactiveAsync(Guid deviceId, CancellationToken cancellationToken = default)
        {
            await _context.Devices
            .Where(d => d.Id == deviceId)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.IsActive, false), cancellationToken);
        }
    }
}