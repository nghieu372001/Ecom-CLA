

using Ecom.Application.Common.Results;
using ErrorOr;

namespace Ecom.Application.Features.Authentication.Common.Interfaces;

public interface IGoogleOAuthService
{
    string GetAuthorizationUrl(string userAgent, string ip, CancellationToken cancellationToken);
    Task<ErrorOr<GoogleOAuthResult>> GoogleCallback(string code, string state, CancellationToken cancellationToken);
}