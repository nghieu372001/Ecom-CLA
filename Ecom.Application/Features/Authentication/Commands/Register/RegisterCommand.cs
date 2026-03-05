
using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.Register
{
    public record RegisterCommand(string Email, string UserName, string PhoneNumber, string Password, string ConfirmPassword) : IRequest<ErrorOr<UserResult>>;
}