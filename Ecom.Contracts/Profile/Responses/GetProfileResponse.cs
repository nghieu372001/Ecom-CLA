

namespace Ecom.Contracts.Profile.Responses;

public record GetProfileResponse(int Id, string UserName, string Email, string PhoneNumber, string AvatarUrl, int Status, string StatusName, List<string> Roles);