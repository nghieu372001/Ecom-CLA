

namespace Ecom.Contracts.Profile.Requests;

public record EditProfileRequest(string Email, string UserName, string AvatarUrl, string PhoneNumber);