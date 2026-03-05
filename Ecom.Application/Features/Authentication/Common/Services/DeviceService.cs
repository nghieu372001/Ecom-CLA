


using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Entities;

namespace Ecom.Application.Features.Authentication.Common.Services;

public class DeviceService : IDeviceService
{
    private readonly IUnitOfWork _unitOfWork;

    public DeviceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Device> ResolveAndPersistDeviceAsync(int userId, string userAgent, string ip, CancellationToken ct)
    {
        // Tìm device dựa trên fingerprint (không chỉ IP + UserAgent)
        var existingDevice = await _unitOfWork.Devices.FindDeviceAsync(userId, userAgent, ip, ct);

        if (existingDevice is not null)
        {
            // Device đã tồn tại → Update activity
            existingDevice.LastActive = DateTime.UtcNow;
            existingDevice.IsActive = true;
            existingDevice.Ip = ip; // Update IP (có thể thay đổi)
            _unitOfWork.Devices.Update(existingDevice);

            return existingDevice;
        }

        // Device mới → Create
        var newDevice = new Device
        {
            UserId = userId,
            UserAgent = userAgent,
            Ip = ip,
            IsActive = true,
            LastActive = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _unitOfWork.Devices.Add(newDevice);
        return newDevice;
    }
}