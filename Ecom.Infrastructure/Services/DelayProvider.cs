
using Ecom.Application.Common.Interfaces.Services;

namespace Ecom.Infrastructure.Services;

public class DelayProvider : IDelayProvider
{
    public async Task DelayResponse(double seconds, CancellationToken cancellationToken = default)
    {
        await Task.Delay(TimeSpan.FromSeconds(seconds), cancellationToken);
    }
}
