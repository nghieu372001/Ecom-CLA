using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.MfaDisableRequest;

public record MfaDisableRequestCommand(string Email) : IRequest<ErrorOr<MessageResult>>;