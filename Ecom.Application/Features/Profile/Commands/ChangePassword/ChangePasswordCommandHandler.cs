
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;
    public ChangePasswordCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IIdentityService identityService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _identityService = identityService;
    }

    public async Task<ErrorOr<MessageResult>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUserService.UserId, cancellationToken);
        if (user == null) return DomainErrors.User.NotFound;
        var passwordValidationResult = await _identityService.ValidateUserPasswordAsync(user, request.CurrentPassword, cancellationToken);
        if (passwordValidationResult.IsError)
        {
            return passwordValidationResult.Errors;
        }

        var changePasswordResult = await _identityService.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword, cancellationToken);
        if (changePasswordResult.IsError)
        {
            return changePasswordResult.Errors;
        }

        user.UpdatedById = user.Id;
        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new MessageResult(Message: "Password changed successfully");
    }
}