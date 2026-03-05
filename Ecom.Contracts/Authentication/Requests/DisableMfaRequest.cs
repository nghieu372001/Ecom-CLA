

namespace Ecom.Contracts.Authentication.Requests;

public record DisableMfaRequest(string Email, string Code);