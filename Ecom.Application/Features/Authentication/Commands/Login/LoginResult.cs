
using Ecom.Application.Common.Results;

namespace Ecom.Application.Features.Authentication.Commands.Login;

public abstract record LoginResult
{
  public sealed record Authenticated(AuthenticatedResult Data) : LoginResult;
  public sealed record MfaRequired(string MfaToken) : LoginResult;
}