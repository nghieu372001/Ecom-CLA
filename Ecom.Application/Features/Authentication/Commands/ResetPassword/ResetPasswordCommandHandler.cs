

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.ResetPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;
    public ResetPasswordCommandHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    {
        _unitOfWork = unitOfWork;
        _identityService = identityService;
    }
    public async Task<ErrorOr<MessageResult>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            return DomainErrors.User.EmailNotFound;
        }
        if (user.Status == UserStatus.Inactive)
        {
            return DomainErrors.User.Inactive;
        }

        if (user.EmailConfirmed == false)
        {
            return DomainErrors.User.EmailNotConfirmed;
        }

        var verficationCode = await _unitOfWork.VerificationCodes.FindVerificationCodeAsync(user.Id, TokenPurpose.ForgotPassword, cancellationToken);

        if (verficationCode is null || verficationCode.Expires < DateTime.UtcNow)
        {
            if (verficationCode is not null)
            {
                _unitOfWork.VerificationCodes.Remove(verficationCode);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            return DomainErrors.VerificationCode.Invalid;
        }

        _unitOfWork.VerificationCodes.Remove(verficationCode);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var removePasswordResult = await _identityService.RemovePasswordAsync(user, cancellationToken);
        if (removePasswordResult.IsError)
        {
            return removePasswordResult.Errors;
        }

        var addPasswordResult = await _identityService.AddPasswordAsync(user, request.NewPassword, cancellationToken);
        if (addPasswordResult.IsError)
        {
            return addPasswordResult.Errors;
        }
        return new MessageResult("Password has been reset successfully.");
    }
}