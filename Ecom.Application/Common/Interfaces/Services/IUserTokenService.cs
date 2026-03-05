
namespace Ecom.Application.Common.Interfaces.Services;

public interface IUserTokenService
{
    string GenerateUserToken();
    DateTime GetExpiryUtc();
}