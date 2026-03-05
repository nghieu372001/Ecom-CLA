

namespace Ecom.Contracts.Authentication.Requests
{
    public record RegisterRequest(
        string Email,
        string UserName,
        string PhoneNumber,
        string Password,
        string ConfirmPassword
    );
}