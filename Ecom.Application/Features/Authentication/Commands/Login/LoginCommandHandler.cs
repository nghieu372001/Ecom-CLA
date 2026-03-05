
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, ErrorOr<LoginResult>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IDeviceService _deviceService;
        private readonly IMfaService _mfaService;
        private readonly IIdentityService _identityService;
        public LoginCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService, IIdentityService identityService, IMfaService mfaService, IDeviceService deviceService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _identityService = identityService;
            _mfaService = mfaService;
            _deviceService = deviceService;
        }
        public async Task<ErrorOr<LoginResult>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // 1. Validate user & password
            var user = await _unitOfWork.Users.FindByEmailAsync(request.Email, cancellationToken);
            if (user is null)
                return DomainErrors.Authentication.InvalidCredentials;

            var passwordValidationResult = await _identityService.ValidateUserPasswordAsync(user, request.Password);
            if (passwordValidationResult.IsError)
                return passwordValidationResult.Errors;

            if (user.EmailConfirmed == false)
                return DomainErrors.User.EmailNotConfirmed;

            //2.Check MFA
            if (user.TwoFactorEnabled)
            {
                var mfaToken = _mfaService.GenerateMfaToken(user.Email!);
                return new LoginResult.MfaRequired(mfaToken);
            }

            // 3. Find or Create Device (Guid → không cần SaveChanges trước)
            var device = await _deviceService.ResolveAndPersistDeviceAsync(user.Id, request.ClientInfo.UserAgent, request.ClientInfo.Ip, cancellationToken);


            // 4. Tạo Refresh Token mới trước để có token string cho ReplacedByToken
            var newRefreshToken = _tokenService.GenerateRefreshToken(user);
            newRefreshToken.DeviceId = device.Id;

            // 5. Revoke toàn bộ active token của device này (nếu có)
            await _unitOfWork.RefreshTokens.RevokeAllByUserIdAsync(
                user.Id,
                device.Id,
                newRefreshToken.Token,
                cancellationToken
            );

            // 6. Thêm Refresh Token 
            _unitOfWork.RefreshTokens.Add(newRefreshToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 7. Generate access token
            var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

            var authenticatedResult = new AuthenticatedResult(accessToken, newRefreshToken.Token);
            return new LoginResult.Authenticated(authenticatedResult);
        }
    }
}