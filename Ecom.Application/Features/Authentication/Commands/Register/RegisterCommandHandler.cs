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

namespace Ecom.Application.Features.Authentication.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ErrorOr<UserResult>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserManagementService _userManagementService;
        private readonly IIdentityService _identityService;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IUserTokenService _userTokenService;
        private readonly IMapper _mapper;

        public RegisterCommandHandler(
            IUnitOfWork unitOfWork,
            IEmailService emailService,
            IEmailTemplateService emailTemplateService,
            IUserTokenService userTokenService,
            IUserManagementService userManagementService,
            IIdentityService identityService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
            _userTokenService = userTokenService;
            _userManagementService = userManagementService;
            _identityService = identityService;
            _mapper = mapper;
        }

        public async Task<ErrorOr<UserResult>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if (await _unitOfWork.Users.CheckEmailExistsAsync(request.Email, cancellationToken))
            {
                return DomainErrors.User.EmailAlreadyExists;
            }

            //Tạo User
            var userToAdd = new AppUser
            {
                UserName = request.UserName.ToLower(),
                Email = request.Email,
                Status = UserStatus.Active,
                PhoneNumber = request.PhoneNumber,
                EmailConfirmed = false,
                LockoutEnabled = true,
            };
            var createUserResult = await _identityService.CreateUserAsync(userToAdd, request.Password);
            if (createUserResult.IsError)
            {
                return createUserResult.Errors;
            }

            //Thêm Role Client cho user
            var addToRoleResult = await _userManagementService.AddToRoleAsync(userToAdd, RoleName.Client.ToString());
            if (addToRoleResult.IsError)
            {
                return addToRoleResult.Errors;
            }

            //Tạo verification code
            var code = _userTokenService.GenerateUserToken();
            var userToken = new AppUserToken
            {
                UserId = userToAdd.Id,
                Name = TokenPurpose.EmailConfirmation.ToString(),
                Expires = _userTokenService.GetExpiryUtc(),
                Value = code,
                LoginProvider = string.Empty
            };
            _unitOfWork.VerificationCodes.Add(userToken);

            //Render email template - Confirm email template
            var templateResult = _emailTemplateService.RenderTemplateEmail(userToAdd, code, TokenPurpose.EmailConfirmation);
            if (templateResult.IsError)
            {
                return templateResult.Errors;
            }

            //Gửi mail xác nhận
            var emailSend = new SendEmailRequest(userToAdd.Email!, "Verify your email address", templateResult.Value);
            var emailResult = await _emailService.SendEmailAsync(emailSend, cancellationToken);
            if (emailResult.IsError)
            {
                return emailResult.Errors;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<UserResult>(userToAdd);
        }
    }
}