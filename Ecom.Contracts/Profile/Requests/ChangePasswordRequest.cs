

namespace Ecom.Contracts.Profile.Requests;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmNewPassword);