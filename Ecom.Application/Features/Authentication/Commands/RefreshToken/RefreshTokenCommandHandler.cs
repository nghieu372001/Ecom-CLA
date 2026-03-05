

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Application.Features.Authentication.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, ErrorOr<AuthenticatedResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    public RefreshTokenCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
    }
    public async Task<ErrorOr<AuthenticatedResult>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // 1. Tìm token trong DB
        var existingToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(request.Token, cancellationToken);
        if (existingToken is null)
            return DomainErrors.RefreshToken.Invalid;

        // 2. Reuse Detection: token đã revoked → có thể bị leak → revoke toàn bộ user
        if (existingToken.IsRevoked)
        {
            await _unitOfWork.RefreshTokens.RevokeAllByUserIdAsync(
                existingToken.UserId,
                existingToken.DeviceId,
                request.Token,
                cancellationToken
            );
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return DomainErrors.RefreshToken.ReuseDetected;
        }

        // 3. Kiểm tra hết hạn
        if (existingToken.ExpiresAt <= DateTime.UtcNow)
            return DomainErrors.RefreshToken.Expired;

        // 4. Kiểm tra user
        var user = await _unitOfWork.Users.FindByIdAsync(existingToken.UserId, cancellationToken);
        if (user is null)
            return DomainErrors.User.NotFound;

        // 5. Rotate: revoke RT cũ → tạo RT mới
        var newRefreshToken = _tokenService.GenerateRefreshToken(user);
        newRefreshToken.DeviceId = existingToken.DeviceId;

        existingToken.IsRevoked = true;
        existingToken.RevokedAt = DateTime.UtcNow;
        existingToken.ReplacedByToken = newRefreshToken.Token;

        _unitOfWork.RefreshTokens.Update(existingToken);
        _unitOfWork.RefreshTokens.Add(newRefreshToken);

        // 6. Cập nhật device activity
        await _unitOfWork.Devices.UpdateLastActiveAsync(existingToken.DeviceId, cancellationToken);

        // 7. Cấp AT mới
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var result = new AuthenticatedResult(accessToken, newRefreshToken.Token);
        return result;
    }
}