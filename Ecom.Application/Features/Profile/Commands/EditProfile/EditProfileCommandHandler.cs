

using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Models;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using ErrorOr;
using MapsterMapper;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.EditProfile;

public class EditProfileCommandHandler : IRequestHandler<EditProfileCommand, ErrorOr<UserResult>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserManagementService _userManagementService;
    private readonly IUserTokenService _userTokenService;
    private readonly IEmailTemplateService _emailTemplateService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;


    public EditProfileCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IUserManagementService userManagementService, IUserTokenService userTokenService, IEmailTemplateService emailTemplateService, IEmailService emailService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _userManagementService = userManagementService;
        _userTokenService = userTokenService;
        _emailTemplateService = emailTemplateService;
        _emailService = emailService;
        _mapper = mapper;
    }
    public async Task<ErrorOr<UserResult>> Handle(EditProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUserService.UserId, cancellationToken);
        if (user is null) return DomainErrors.User.NotFound;

        if (await _unitOfWork.Users.CheckEmailExistsByOtherUserAsync(request.Email, user.Id, cancellationToken))
        {
            return DomainErrors.User.EmailAlreadyExists;
        }

        // Update user properties
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            bool isEmailChanged = !string.Equals(user.Email, request.Email, StringComparison.OrdinalIgnoreCase);
            var updateEmailResult = await _userManagementService.SetEmailAsync(user, request.Email, cancellationToken);
            if (updateEmailResult.IsError)
            {
                return updateEmailResult.Errors;
            }

            if (isEmailChanged)
            {
                //Confirm Email 
                user.EmailConfirmed = false;
                var sendEmailResult = await SendEmailConfirmationAsync(user, cancellationToken);
                if (sendEmailResult.IsError) return sendEmailResult.Errors;
            }
        }

        if (!string.IsNullOrWhiteSpace(request.UserName))
        {
            var updateUserNameResult = await _userManagementService.SetUserNameAsync(user, request.UserName, cancellationToken);
            if (updateUserNameResult.IsError)
            {
                return updateUserNameResult.Errors;
            }
        }

        user.AvatarUrl = !string.IsNullOrWhiteSpace(request.AvatarUrl) ? request.AvatarUrl : user.AvatarUrl;
        user.PhoneNumber = !string.IsNullOrWhiteSpace(request.PhoneNumber) ? request.PhoneNumber : user.PhoneNumber;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResult>(user);
    }

    #region Private Methods
    private async Task<ErrorOr<Success>> SendEmailConfirmationAsync(AppUser user, CancellationToken cancellationToken)
    {
        var code = _userTokenService.GenerateUserToken();
        var userToken = new AppUserToken
        {
            UserId = user.Id,
            Name = TokenPurpose.EmailConfirmation.ToString(),
            Expires = _userTokenService.GetExpiryUtc(),
            Value = code,
            LoginProvider = string.Empty
        };
        _unitOfWork.VerificationCodes.Add(userToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        //Render email template - Confirm email template
        var templateResult = _emailTemplateService.RenderTemplateEmail(user, code, TokenPurpose.EmailConfirmation);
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

        return Result.Success;
    }
    #endregion
}