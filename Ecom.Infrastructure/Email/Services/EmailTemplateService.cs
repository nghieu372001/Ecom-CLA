using Ecom.Application.Common.Interfaces.Services;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using Ecom.Infrastructure.Identity.Options;
using ErrorOr;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure.Email.Services;

public class EmailTemplateService : IEmailTemplateService
{
    private readonly OtpSettings _otpSettings;

    public EmailTemplateService(IOptions<OtpSettings> otpOptions)
    {
        _otpSettings = otpOptions.Value;
    }

    public ErrorOr<string> RenderTemplateEmail(AppUser user, string code, TokenPurpose type)
    {
        var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

        var templateFileName = type switch
        {
            TokenPurpose.EmailConfirmation => "email_confirm.html",
            TokenPurpose.ForgotPassword => "forgot_password.html",
            TokenPurpose.DisableMfa => "mfa_disable.html",
            _ => null
        };

        if (templateFileName == null)
        {
            return DomainErrors.VerificationCode.InvalidType;
        }

        var templatePath = Path.Combine(baseDirectory, "Email", "Templates", templateFileName);

        if (!File.Exists(templatePath))
            throw new InvalidOperationException($"Email template not found: {templatePath}");

        var htmlBody = File.ReadAllText(templatePath);

        string messageBody = string.Format(htmlBody, "", user.UserName, user.UserName, user.Email, code, _otpSettings.ExpiresInMinutes);
        return messageBody;
    }
}
