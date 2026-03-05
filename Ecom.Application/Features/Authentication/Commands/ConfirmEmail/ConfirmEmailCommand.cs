

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.ConfirmEmail
{
    public record ConfirmEmailCommand(string Code, string Email) : IRequest<ErrorOr<MessageResult>>;
}