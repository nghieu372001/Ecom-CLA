
using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.GoogleCallback;

public record GoogleCallbackCommand(string Code, string State) : IRequest<ErrorOr<GoogleOAuthResult>>;