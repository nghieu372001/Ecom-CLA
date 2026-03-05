

using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(string AccessToken, string RefreshToken) : IRequest<ErrorOr<Success>>;