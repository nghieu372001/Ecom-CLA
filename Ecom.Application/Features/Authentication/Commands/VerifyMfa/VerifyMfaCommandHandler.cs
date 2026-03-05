
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.VerifyMfa;

public class VerifyMfaCommandHandler : IRequestHandler<VerifyMfaCommand, ErrorOr<AuthenticatedResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDeviceService _deviceService;
    private readonly ITokenService _tokenService;
    private readonly IMfaService _mfaService;
    public VerifyMfaCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService, IMfaService mfaService, IDeviceService deviceService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _mfaService = mfaService;
        _deviceService = deviceService;
    }

    public async Task<ErrorOr<AuthenticatedResult>> Handle(VerifyMfaCommand request, CancellationToken cancellationToken)
    {
        var email = _mfaService.GetUserEmailFromMfaToken(request.MfaToken);
        var user = await _unitOfWork.Users.FindByEmailAsync(email);
        if (user is null) return DomainErrors.User.NotFound;

        //Check enabled 2FA cho user
        var isTwoFactorEnabledResult = await _mfaService.GetTwoFactorEnabledAsync(user);
        if (!isTwoFactorEnabledResult)
        {
            return DomainErrors.Mfa.NotEnabled;
        }

        var validateCode = await _unitOfWork.VerificationCodes.FindVerificationCodeAsync(user.Id, TokenPurpose.Mfas, cancellationToken);
        if (validateCode is null)
        {
            return DomainErrors.VerificationCode.Invalid;
        }

        //Verify code OTP có hợp lệ không
        //validateCode.Value chính là mã Secret đã được lưu khi tạo mã QR code, nó sẽ được dùng để verify mã OTP mà user nhập vào
        var isValid = _mfaService.VerifyMfaCode(validateCode.Value ?? "", request.Code);
        if (!isValid)
        {
            return DomainErrors.Mfa.OtpInvalid;
        }

        //Device (Find or Create)
        var device = await _deviceService.ResolveAndPersistDeviceAsync(user.Id, request.ClientInfo.UserAgent, request.ClientInfo.Ip, cancellationToken);

        //Generate access token và refresh token
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
        var refreshToken = _tokenService.GenerateRefreshToken(user);
        refreshToken.DeviceId = device.Id;

        await _unitOfWork.RefreshTokens.RevokeAllByUserIdAsync(
            user.Id,
            device.Id,
            refreshToken.Token,
            cancellationToken
        );

        _unitOfWork.RefreshTokens.Add(refreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var authenticatedResult = new AuthenticatedResult(accessToken, refreshToken.Token);
        return authenticatedResult;
    }
}