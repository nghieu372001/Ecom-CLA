

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.DisableMfa;

public record DisableMfaCommand(string Password) : IRequest<ErrorOr<MessageResult>>;