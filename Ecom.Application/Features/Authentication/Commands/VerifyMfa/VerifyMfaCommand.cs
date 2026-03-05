using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Models;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.VerifyMfa;

public record VerifyMfaCommand(string MfaToken, string Code, ClientInfo ClientInfo) : IRequest<ErrorOr<AuthenticatedResult>>;