
using FluentValidation;

namespace Ecom.Application.Features.Authentication.Commands.GoogleCallback;

public class GoogleCallbackCommandValidator : AbstractValidator<GoogleCallbackCommand>
{
    public GoogleCallbackCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithErrorCode("Authentication.CodeRequired")
            .WithMessage("A valid code is required");

        RuleFor(x => x.State)
            .NotEmpty()
            .WithErrorCode("Authentication.StateRequired")
            .WithMessage("A valid state is required");
    }
}