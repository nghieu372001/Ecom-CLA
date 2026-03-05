

using Ecom.Application.Common.Errors;
using FluentValidation;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace Ecom.Application.Features.Authentication.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithErrorCode(ValidationErrors.Email.Codes.Required)
                .WithMessage(ValidationErrors.Email.Messages.Required);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithErrorCode(ValidationErrors.Password.Codes.Required)
                .WithMessage(ValidationErrors.Password.Messages.Required);

            RuleFor(x => x.Password)
                .MinimumLength(8)
                .WithErrorCode(ValidationErrors.Password.Codes.TooShort)
                .WithState(_ => new { minLength = 8 })
                .WithMessage(ValidationErrors.Password.Messages.TooShort);
        }
    }
}