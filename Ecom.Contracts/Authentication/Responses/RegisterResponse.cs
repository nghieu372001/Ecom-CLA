namespace Ecom.Contracts.Authentication.Responses
{
    public record RegisterResponse(int Id, string Email, string UserName, string PhoneNumber, int Status, string StatusName);
}