using Ecom.Application.Features.Authentication.Models;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.Login
{
    public record LoginCommand(string Email, string Password, ClientInfo ClientInfo) : IRequest<ErrorOr<LoginResult>>;
}