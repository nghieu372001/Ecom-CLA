
using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.RefreshToken;

public record RefreshTokenCommand(string Token) : IRequest<ErrorOr<AuthenticatedResult>>;
