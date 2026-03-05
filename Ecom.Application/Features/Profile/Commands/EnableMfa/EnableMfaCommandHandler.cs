

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.EnableMfa;

public class EnableMfaCommandHandler : IRequestHandler<EnableMfaCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IIdentityService _identityService;
    private readonly IMfaService _mfaService;
    public EnableMfaCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IIdentityService identityService, IMfaService mfaService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _identityService = identityService;
        _mfaService = mfaService;
    }
    public async Task<ErrorOr<MessageResult>> Handle(EnableMfaCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUserService.UserId);
        if (user is null) return DomainErrors.User.NotFound;

        var passwordValidationResult = await _identityService.ValidateUserPasswordAsync(user, request.Password);
        if (passwordValidationResult.IsError) return passwordValidationResult.Errors;

        var isOtpValid = _mfaService.VerifyMfaCode(request.Secret, request.Code);
        if (!isOtpValid) return DomainErrors.Mfa.OtpInvalid;

        //Bật 2FA (TwoFactorEnabled = true trong bảng AspNetUsers) cho user
        var enableMfaResult = await _mfaService.SetTwoFactorEnabledAsync(user, enableTwoFactor: true);
        if (enableMfaResult.IsError) return enableMfaResult.Errors;

        //Lưu secret key vào bảng AspNetUserTokens để sau này dùng khi user đăng nhập bằng 2FA
        var setAuthTokenResult = await _mfaService.SetAuthenticationTokenAsync(user, request.Secret);
        if (setAuthTokenResult.IsError) return setAuthTokenResult.Errors;

        return new MessageResult("MFA has been enabled successfully.");
    }
}