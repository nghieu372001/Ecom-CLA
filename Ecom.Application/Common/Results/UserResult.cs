

using Ecom.Domain.Enums;

namespace Ecom.Application.Common.Results;

public record UserResult(
    int Id,
    string Email,
    string UserName,
    string AvatarUrl,
    string PhoneNumber,
    UserStatus Status
)
{
    public string StatusName => Status.ToString();
}