

namespace Ecom.Contracts.Authentication.Requests;

public record VerifyMfaRequest(string MfaToken, string Code);