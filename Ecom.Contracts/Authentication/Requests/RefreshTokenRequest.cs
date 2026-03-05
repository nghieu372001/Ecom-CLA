

namespace Ecom.Contracts.Authentication.Requests;


// This request doesn't need any properties because the refresh token will be retrieved from the HTTP-only cookie by the controller.
public record RefreshTokenRequest();