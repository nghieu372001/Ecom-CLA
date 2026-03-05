

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.EditProfile;

public record EditProfileCommand(string Email, string UserName, string AvatarUrl, string PhoneNumber) : IRequest<ErrorOr<UserResult>>;
