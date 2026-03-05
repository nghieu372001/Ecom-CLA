
using Ecom.Application.Common.Interfaces.Persistence;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Ecom.Infrastructure.Cronjob;

[DisallowConcurrentExecution]
public class ExpiredTokenCleanupJob : IJob
{
    private readonly ILogger<ExpiredTokenCleanupJob> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public ExpiredTokenCleanupJob(ILogger<ExpiredTokenCleanupJob> logger, IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting ExpiredTokenCleanupJob at {Time}", DateTimeOffset.Now);

        try
        {
            await _unitOfWork.RefreshTokens.DeleteRevokedTokensAsync(context.CancellationToken);

            _logger.LogInformation("Completed ExpiredTokenCleanupJob at {Time}", DateTimeOffset.Now);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while executing ExpiredTokenCleanupJob at {Time}", DateTimeOffset.Now);
        }
    }
}