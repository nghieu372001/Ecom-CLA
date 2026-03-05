

using Ecom.Application.Common.Results;
using Ecom.Application.Features.Profile.Commands.ChangePassword;
using Ecom.Application.Features.Profile.Commands.DisableMfa;
using Ecom.Application.Features.Profile.Commands.EditProfile;
using Ecom.Application.Features.Profile.Commands.EnableMfa;
using Ecom.Application.Features.Profile.Queries.GetMfaStatus;
using Ecom.Application.Features.Profile.Queries.GetProfile;
using Ecom.Application.Features.Profile.Queries.GetQrCode;
using Ecom.Contracts.Profile.Requests;
using Ecom.Contracts.Profile.Responses;
using Mapster;

namespace Ecom.Api.Common.Mapping;

public class ProfileMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Add your mapping configurations here
        //Get Profile
        config.NewConfig<GetProfileResult, GetProfileResponse>()
               .Map(dest => dest.Id, src => src.User.Id)
               .Map(dest => dest.Email, src => src.User.Email)
               .Map(dest => dest.UserName, src => src.User.UserName)
               .Map(dest => dest.AvatarUrl, src => src.User.AvatarUrl)
               .Map(dest => dest.PhoneNumber, src => src.User.PhoneNumber)
               .Map(dest => dest.Status, src => src.User.Status)
               .Map(dest => dest.StatusName, src => src.User.Status.ToString())
               .Map(dest => dest.Roles, src => src.Roles);

        //Change Password
        config.NewConfig<ChangePasswordRequest, ChangePasswordCommand>();
        config.NewConfig<MessageResult, ChangePasswordResponse>();

        //Edit Profile
        config.NewConfig<EditProfileRequest, EditProfileCommand>();
        config.NewConfig<UserResult, EditProfileResponse>();

        //Get QR Code
        config.NewConfig<GetQrCodeQuery, GetQrCodeRequest>();
        config.NewConfig<QrCodeResult, GetQrCodeResponse>();

        //Mfa Enable
        config.NewConfig<EnableMfaRequest, EnableMfaCommand>();
        config.NewConfig<MessageResult, EnableMfaResponse>();

        //Mfa Disable
        config.NewConfig<DisableMfaRequest, DisableMfaCommand>();
        config.NewConfig<MessageResult, DisableMfaResponse>();

        //Get Mfa Status
        config.NewConfig<GetMfaStatusRequest, GetMfaStatusQuery>();
        config.NewConfig<MfaStatusResult, GetMfaStatusResponse>();
    }
}