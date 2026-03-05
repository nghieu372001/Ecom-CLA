

using FluentValidation;

namespace Ecom.Application.Features.Authentication.Commands.RefreshToken
{
    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty()
                .WithErrorCode("RefreshToken.Required")
                .WithMessage("Refresh token is required.");
        }
    }
}