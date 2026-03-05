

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

namespace Ecom.Application.Features.Authentication.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IUserTokenService _userTokenService;
    private readonly IDelayProvider _delayProvider;
    public ForgotPasswordCommandHandler(IUnitOfWork unitOfWork, IEmailService emailService, IEmailTemplateService emailTemplateService, IUserTokenService userTokenService, IDelayProvider delayProvider)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _emailTemplateService = emailTemplateService;
        _userTokenService = userTokenService;
        _delayProvider = delayProvider;
    }

    public async Task<ErrorOr<MessageResult>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByEmailAsync(request.Email, cancellationToken);
        if (user is null)
        {
            await _delayProvider.DelayResponse(1.5, cancellationToken);
            return new MessageResult("Forgot password email sent successfully");
        }

        if (user.Status == UserStatus.Inactive)
        {
            return DomainErrors.User.Inactive;
        }

        if (user.EmailConfirmed == false)
        {
            return DomainErrors.User.EmailNotConfirmed;
        }

        //Tạo verification code
        var code = _userTokenService.GenerateUserToken();
        var userToken = new AppUserToken
        {
            UserId = user.Id,
            Name = TokenPurpose.ForgotPassword.ToString(),
            Expires = _userTokenService.GetExpiryUtc(),
            Value = code,
            LoginProvider = string.Empty
        };
        _unitOfWork.VerificationCodes.Add(userToken);

        //Send Email
        var templateResult = _emailTemplateService.RenderTemplateEmail(user, code, TokenPurpose.ForgotPassword);
        if (templateResult.IsError)
        {
            return templateResult.Errors;
        }

        //Gửi mail xác nhận
        var emailSend = new SendEmailRequest(user.Email!, "Forgot password request", templateResult.Value);
        var emailResult = await _emailService.SendEmailAsync(emailSend, cancellationToken);
        if (emailResult.IsError)
        {
            return emailResult.Errors;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new MessageResult("Forgot password email sent successfully");
    }
}