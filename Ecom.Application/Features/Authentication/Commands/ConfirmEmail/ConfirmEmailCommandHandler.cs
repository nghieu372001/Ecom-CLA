using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Results;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.ConfirmEmail
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, ErrorOr<MessageResult>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ConfirmEmailCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ErrorOr<MessageResult>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.FindByEmailAsync(request.Email, cancellationToken);
            if (user == null) return DomainErrors.User.NotFound;
            if (user.Status == UserStatus.Inactive) return DomainErrors.User.Inactive;
            if (user.EmailConfirmed) return DomainErrors.User.EmailAlreadyConfirmed;

            var verificationCode = await _unitOfWork.VerificationCodes.FindVerificationCodeAsync(user.Id, TokenPurpose.EmailConfirmation, cancellationToken);
            if (verificationCode == null || verificationCode.Expires < DateTime.UtcNow)
            {
                if (verificationCode != null)
                {
                    _unitOfWork.VerificationCodes.Remove(verificationCode);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                return DomainErrors.VerificationCode.Invalid;
            }

            _unitOfWork.VerificationCodes.Remove(verificationCode);
            user.EmailConfirmed = true;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new MessageResult("Email confirmed successfully.");
        }
    }
}