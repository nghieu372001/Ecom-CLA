
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Authentication.Commands.GoogleCallback;

public class GoogleCallbackCommandHandler : IRequestHandler<GoogleCallbackCommand, ErrorOr<GoogleOAuthResult>>
{
    private readonly IGoogleOAuthService _googleOAuthService;
    public GoogleCallbackCommandHandler(IGoogleOAuthService googleOAuthService)
    {
        _googleOAuthService = googleOAuthService;
    }
    public async Task<ErrorOr<GoogleOAuthResult>> Handle(GoogleCallbackCommand request, CancellationToken cancellationToken)
    {
        var result = await _googleOAuthService.GoogleCallback(request.Code, request.State, cancellationToken);
        if (result.IsError)
        {
            return result.Errors;
        }
        return result;
    }
}