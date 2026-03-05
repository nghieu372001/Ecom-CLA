namespace Ecom.Contracts.Authentication.Responses;

public abstract record LoginResponse
{
    public sealed record Authenticated(string AccessToken) : LoginResponse;

    public sealed record MfaRequired(string MfaToken) : LoginResponse;
}