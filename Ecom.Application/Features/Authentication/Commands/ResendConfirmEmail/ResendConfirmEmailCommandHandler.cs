

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Models;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.ResendConfirmEmail;

public class ResendConfirmEmailCommandHandler : IRequestHandler<ResendConfirmEmailCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserTokenService _userTokenService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailService _emailService;
    private readonly IDelayProvider _delayProvider;
    public ResendConfirmEmailCommandHandler(IUnitOfWork unitOfWork, IUserTokenService userTokenService, IEmailTemplateService emailTemplateService, IEmailService emailService, IDelayProvider delayProvider)
    {
        _unitOfWork = unitOfWork;
        _userTokenService = userTokenService;
        _emailTemplateService = emailTemplateService;
        _emailService = emailService;
        _delayProvider = delayProvider;
    }
    public async Task<ErrorOr<MessageResult>> Handle(ResendConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            await _delayProvider.DelayResponse(1.5, cancellationToken);
            return new MessageResult(Message: "Send email confirmed successfully.");
        }

        if (user.Status == UserStatus.Inactive)
        {
            return DomainErrors.User.Inactive;
        }
        if (user.EmailConfirmed == true)
        {
            return DomainErrors.User.EmailAlreadyConfirmed;
        }

        //Tạo code verfication
        var verificationCode = await _unitOfWork.VerificationCodes.FindVerificationCodeAsync(user.Id, TokenPurpose.EmailConfirmation, cancellationToken);
        if (verificationCode is null)
        {
            var newVerificationCode = new AppUserToken
            {
                UserId = user.Id,
                Name = TokenPurpose.EmailConfirmation.ToString(),
                Value = _userTokenService.GenerateUserToken(),
                Expires = _userTokenService.GetExpiryUtc()
            };
            _unitOfWork.VerificationCodes.Add(newVerificationCode);
            verificationCode = newVerificationCode;
        }
        else
        {
            verificationCode.Value = _userTokenService.GenerateUserToken();
            verificationCode.Expires = _userTokenService.GetExpiryUtc();
        }
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        //Render email template - Confirm email template
        var templateResult = _emailTemplateService.RenderTemplateEmail(user, verificationCode.Value, TokenPurpose.EmailConfirmation);
        if (templateResult.IsError)
        {
            return templateResult.Errors;
        }

        //Gửi mail xác nhận
        var emailSend = new SendEmailRequest(user.Email!, "Verify your email address", templateResult.Value);
        var emailResult = await _emailService.SendEmailAsync(emailSend, cancellationToken);
        if (emailResult.IsError)
        {
            return emailResult.Errors;
        }

        return new MessageResult(Message: "Send email confirmed successfully.");
    }
}