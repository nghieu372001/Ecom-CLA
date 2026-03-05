

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.DisableMfa;

public class DisableMfaCommandHandler : IRequestHandler<DisableMfaCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IIdentityService _identityService;
    private readonly IMfaService _mfaService;
    public DisableMfaCommandHandler(ICurrentUserService currentUserService, IUnitOfWork unitOfWork, IIdentityService identityService, IMfaService mfaService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _identityService = identityService;
        _mfaService = mfaService;
    }

    public async Task<ErrorOr<MessageResult>> Handle(DisableMfaCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUserService.UserId, cancellationToken);
        if (user is null) return DomainErrors.User.NotFound;

        var passwordValidationResult = await _identityService.ValidateUserPasswordAsync(user, request.Password, cancellationToken);
        if (passwordValidationResult.IsError) return passwordValidationResult.Errors;

        //Tắt 2FA (TwoFactorEnabled = false trong bảng AspNetUsers) cho user
        var disableMfaResult = await _mfaService.SetTwoFactorEnabledAsync(user, false, cancellationToken);
        if (disableMfaResult.IsError) return disableMfaResult.Errors;

        var removeTokenResult = await _mfaService.RemoveAuthenticationTokenAsync(user, cancellationToken);
        if (removeTokenResult.IsError) return removeTokenResult.Errors;

        return new MessageResult("MFA has been successfully disabled.");
    }
}