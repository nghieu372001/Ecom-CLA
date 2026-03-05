

using System.Data;
using FluentValidation;

namespace Ecom.Application.Features.Profile.Commands.DisableMfa;

public class DisableMfaCommandValidator : AbstractValidator<DisableMfaCommand>
{
  public DisableMfaCommandValidator()
  {
    RuleFor(x => x.Password)
        .NotEmpty().WithMessage("Password is required.")
        .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
  }
}