

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Commands.EnableMfa;

public record EnableMfaCommand(string Password, string Secret, string Code) : IRequest<ErrorOr<MessageResult>>;