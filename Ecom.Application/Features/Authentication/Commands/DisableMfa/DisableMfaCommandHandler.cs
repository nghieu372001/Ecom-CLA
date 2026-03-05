

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.DisableMfa;

public class DisableMfaCommandHandler : IRequestHandler<DisableMfaCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserTokenService _userTokenService;
    private readonly IMfaService _mfaService;
    private readonly IDelayProvider _delayProvider;
    public DisableMfaCommandHandler(IUnitOfWork unitOfWork, IUserTokenService userTokenService, IMfaService mfaService, IDelayProvider delayProvider)
    {
        _unitOfWork = unitOfWork;
        _userTokenService = userTokenService;
        _mfaService = mfaService;
        _delayProvider = delayProvider;
    }

    public async Task<ErrorOr<MessageResult>> Handle(DisableMfaCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            await _delayProvider.DelayResponse(1.5, cancellationToken);
            return new MessageResult(Message: "MFA disabled successfully.");
        }

        if (user.Status == UserStatus.Inactive)
        {
            return DomainErrors.User.Inactive;
        }

        if (user.EmailConfirmed == false)
        {
            return DomainErrors.User.EmailNotConfirmed;
        }

        var userToken = await _unitOfWork.VerificationCodes.FindVerificationCodeAsync(user.Id, TokenPurpose.DisableMfa, cancellationToken);

        if (userToken is null || userToken.Expires < DateTime.UtcNow)
        {
            if (userToken is not null)
            {
                _unitOfWork.VerificationCodes.Remove(userToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            return DomainErrors.VerificationCode.Invalid;
        }

        _unitOfWork.VerificationCodes.Remove(userToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        //Tắt 2FA (TwoFactorEnabled = false trong bảng AspNetUsers) cho user
        var disableMfaResult = await _mfaService.SetTwoFactorEnabledAsync(user, enableTwoFactor: false, cancellationToken);
        if (disableMfaResult.IsError) return disableMfaResult.Errors;

        //Xóa secret key trong bảng AspNetUserTokens để sau này user không thể dùng 2FA để đăng nhập nữa
        var removeAuthTokenResult = await _mfaService.RemoveAuthenticationTokenAsync(user, cancellationToken);
        if (removeAuthTokenResult.IsError) return removeAuthTokenResult.Errors;

        return new MessageResult(Message: "MFA disabled successfully.");
    }
}