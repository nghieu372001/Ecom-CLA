using Ecom.Application.Common.Errors;
using FluentValidation;

namespace Ecom.Application.Features.Authentication.Commands.ConfirmEmail
{
    public class ConfirmEmailValidator : AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithErrorCode(ValidationErrors.Email.Codes.Required)
                .WithMessage(ValidationErrors.Email.Messages.Required)
                .EmailAddress()
                .WithErrorCode(ValidationErrors.Email.Codes.InvalidFormat)
                .WithMessage(ValidationErrors.Email.Messages.InvalidFormat);

            RuleFor(x => x.Code)
                .NotEmpty()
                .WithErrorCode(ValidationErrors.Code.Codes.Required)
                .WithMessage(ValidationErrors.Code.Messages.Required);
        }
    }
}