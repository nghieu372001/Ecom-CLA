

using Ecom.Domain.Entities;

namespace Ecom.Application.Common.Interfaces.Persistence;

public interface IDeviceRepository
{
    Task<IEnumerable<Device>> FindUserDevicesAsync(int userId, CancellationToken cancellationToken = default);

    Task<Device?> FindDeviceAsync(int userId, string userAgent, string ip, CancellationToken cancellationToken = default);
    Task UpdateLastActiveAsync(Guid deviceId, CancellationToken cancellationToken = default);
    Task SetInactiveAsync(Guid deviceId, CancellationToken cancellationToken = default);

    void Add(Device device);
    void Update(Device device);
    void Remove(Device device);
}