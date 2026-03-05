

using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Application.Features.Authentication.Common.Results;
using MediatR;

namespace Ecom.Application.Features.Authentication.Queries;

public class GetGoogleAuthorizationUrlQueryHandler : IRequestHandler<GetGoogleAuthorizationUrlQuery, GoogleAuthorizationUrlResult>
{
    private readonly IGoogleOAuthService _googleOAuthService;
    public GetGoogleAuthorizationUrlQueryHandler(IGoogleOAuthService googleOAuthService)
    {
        _googleOAuthService = googleOAuthService;
    }
    public async Task<GoogleAuthorizationUrlResult> Handle(GetGoogleAuthorizationUrlQuery request, CancellationToken cancellationToken)
    {
        var url = _googleOAuthService.GetAuthorizationUrl(request.ClientInfo.UserAgent, request.ClientInfo.Ip, cancellationToken);
        return new GoogleAuthorizationUrlResult(url);
    }
}