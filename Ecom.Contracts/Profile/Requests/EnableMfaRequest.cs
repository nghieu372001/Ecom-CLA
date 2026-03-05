

namespace Ecom.Contracts.Profile.Requests;

public record EnableMfaRequest(string Password, string Secret, string Code);