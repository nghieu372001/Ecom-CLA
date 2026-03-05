

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, ErrorOr<Success>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;

    public LogoutCommandHandler(IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Success>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var existingToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (existingToken == null)
        {
            return DomainErrors.RefreshToken.Invalid;
        }

        existingToken.IsRevoked = true;
        existingToken.RevokedAt = DateTime.UtcNow;
        _unitOfWork.RefreshTokens.Update(existingToken);

        // Blacklist AT vào Redis với TTL = thời gian còn lại của AT
        await _cacheService.BlacklistTokenAsync(request.AccessToken, cancellationToken);

        await _unitOfWork.Devices.SetInactiveAsync(existingToken.DeviceId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}