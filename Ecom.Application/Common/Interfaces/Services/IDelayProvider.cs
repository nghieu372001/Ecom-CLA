

namespace Ecom.Application.Common.Interfaces.Services;

public interface IDelayProvider
{
    Task DelayResponse(double seconds, CancellationToken cancellationToken = default);
}