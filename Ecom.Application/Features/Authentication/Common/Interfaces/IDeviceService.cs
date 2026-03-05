


using Ecom.Domain.Entities;

namespace Ecom.Application.Features.Authentication.Common.Interfaces;

public interface IDeviceService
{
    Task<Device> ResolveAndPersistDeviceAsync(int userId, string userAgent, string ip, CancellationToken ct);
}