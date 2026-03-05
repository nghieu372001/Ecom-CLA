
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

namespace Ecom.Application.Features.Authentication.Commands.MfaDisableRequest;

public class MfaDisableRequestCommandHandler : IRequestHandler<MfaDisableRequestCommand, ErrorOr<MessageResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserTokenService _userTokenService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailService _emailService;
    private readonly IDelayProvider _delayProvider;
    public MfaDisableRequestCommandHandler(IUnitOfWork unitOfWork, IUserTokenService userTokenService, IEmailTemplateService emailTemplateService, IEmailService emailService, IDelayProvider delayProvider)
    {
        _unitOfWork = unitOfWork;
        _userTokenService = userTokenService;
        _emailTemplateService = emailTemplateService;
        _emailService = emailService;
        _delayProvider = delayProvider;
    }

    public async Task<ErrorOr<MessageResult>> Handle(MfaDisableRequestCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByEmailAsync(request.Email);
        if (user is null)
        {
            await _delayProvider.DelayResponse(1.5, cancellationToken);
            return new MessageResult("MFA disable request sent successfully. Please check your email to confirm.");
        }

        if (user.Status == UserStatus.Inactive) return DomainErrors.User.Inactive;

        if (user.EmailConfirmed == false) return DomainErrors.User.EmailNotConfirmed;


        //Tạo verification code
        var code = _userTokenService.GenerateUserToken();
        var userToken = new AppUserToken
        {
            UserId = user.Id,
            Name = TokenPurpose.DisableMfa.ToString(),
            Expires = _userTokenService.GetExpiryUtc(),
            Value = code,
            LoginProvider = string.Empty
        };
        _unitOfWork.VerificationCodes.Add(userToken);

        //Send Email
        var templateResult = _emailTemplateService.RenderTemplateEmail(user, code, TokenPurpose.DisableMfa);
        if (templateResult.IsError)
        {
            return templateResult.Errors;
        }

        //Gửi mail xác nhận
        var emailSend = new SendEmailRequest(user.Email!, "MFA disable request", templateResult.Value);
        var emailResult = await _emailService.SendEmailAsync(emailSend, cancellationToken);
        if (emailResult.IsError)
        {
            return emailResult.Errors;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new MessageResult("MFA disable request sent successfully. Please check your email to confirm.");
    }
}