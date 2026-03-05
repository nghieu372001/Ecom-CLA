

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.DisableMfa;

public record DisableMfaCommand(string Email, string Code) : IRequest<ErrorOr<MessageResult>>;
