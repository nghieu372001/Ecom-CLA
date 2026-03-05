using Ecom.Application.Common.Interfaces.Services;
using FluentValidation;

namespace Ecom.Application.Features.Profile.Queries.GetProfile;

public class GetProfileQueryValidator : AbstractValidator<GetProfileQuery>
{
    public GetProfileQueryValidator(ICurrentUserService currentUser)
    {
        RuleFor(_ => currentUser.UserId).GreaterThan(0).WithMessage("User is not authenticated.");
    }
}