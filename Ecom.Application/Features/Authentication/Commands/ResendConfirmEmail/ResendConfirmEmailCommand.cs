

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.ResendConfirmEmail;


public record ResendConfirmEmailCommand(string Email) : IRequest<ErrorOr<MessageResult>>;

