
using FluentValidation;

namespace Ecom.Application.Features.Authentication.Commands.MfaDisableRequest;

public class MfaDisableRequestCommandValidator : AbstractValidator<MfaDisableRequestCommand>
{
    public MfaDisableRequestCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
    }
}