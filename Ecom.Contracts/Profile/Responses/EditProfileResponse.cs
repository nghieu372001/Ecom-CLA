namespace Ecom.Contracts.Profile.Responses;


public record EditProfileResponse(int Id, string Email, string UserName, string AvatarUrl, string PhoneNumber);