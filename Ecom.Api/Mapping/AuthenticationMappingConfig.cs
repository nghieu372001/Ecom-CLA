

using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Commands.ConfirmEmail;
using Ecom.Application.Features.Authentication.Commands.DisableMfa;
using Ecom.Application.Features.Authentication.Commands.ForgotPassword;
using Ecom.Application.Features.Authentication.Commands.Login;
using Ecom.Application.Features.Authentication.Commands.MfaDisableRequest;
using Ecom.Application.Features.Authentication.Commands.Register;
using Ecom.Application.Features.Authentication.Commands.ResendConfirmEmail;
using Ecom.Application.Features.Authentication.Commands.ResetPassword;
using Ecom.Application.Features.Authentication.Commands.VerifyMfa;
using Ecom.Application.Features.Authentication.Common.Results;
using Ecom.Application.Features.Authentication.Queries;
using Ecom.Contracts.Authentication.Requests;
using Ecom.Contracts.Authentication.Responses;
using Mapster;

namespace Ecom.Api.Mapping
{
    public class AuthenticationMappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            //Register
            config.NewConfig<RegisterRequest, RegisterCommand>();
            config.NewConfig<UserResult, RegisterResponse>();

            //Confirm Email
            config.NewConfig<ConfirmEmailRequest, ConfirmEmailCommand>();
            config.NewConfig<MessageResult, ConfirmEmailResponse>();

            //Login
            config.NewConfig<LoginRequest, LoginCommand>();
            config.NewConfig<LoginResult.Authenticated, LoginResponse.Authenticated>()
                .Map(dest => dest.AccessToken, src => src.Data.AccessToken);
            config.NewConfig<LoginResult.MfaRequired, LoginResponse.MfaRequired>();

            //RefreshToken
            config.NewConfig<AuthenticatedResult, RefreshTokenResponse>();

            //Resend Confirm Email
            config.NewConfig<ResendConfirmEmailRequest, ResendConfirmEmailCommand>();
            config.NewConfig<MessageResult, ResendConfirmEmailResponse>();

            //Logout - No need to map since it doesn't have a request or response model

            //Verify Mfa
            config.NewConfig<VerifyMfaRequest, VerifyMfaCommand>();
            config.NewConfig<AuthenticatedResult, VerifyMfaResponse>()
                .Map(dest => dest.AccessToken, src => src.AccessToken);

            //Mfa Disable Request
            config.NewConfig<MfaDisableRequestRequest, MfaDisableRequestCommand>();
            config.NewConfig<MessageResult, MfaDisableRequestResponse>();

            //Mfa Disable
            config.NewConfig<DisableMfaRequest, DisableMfaCommand>();
            config.NewConfig<MessageResult, DisableMfaResponse>();

            //Forgot Password (Send Mail)
            config.NewConfig<ForgotPasswordRequest, ForgotPasswordCommand>();
            config.NewConfig<MessageResult, ForgotPasswordResponse>();

            //Reset Password
            config.NewConfig<ResetPasswordRequest, ResetPasswordCommand>();
            config.NewConfig<ResetPasswordResponse, ResetPasswordResponse>();

            //Get Google Authorization Url
            config.NewConfig<GetGoogleAuthorizationUrlRequest, GetGoogleAuthorizationUrlQuery>();
            config.NewConfig<GoogleAuthorizationUrlResult, GetGoogleAuthorizationUrlResponse>();

            //Google Callback
            config.NewConfig<GoogleOAuthResult, GoogleCallbackResponse>()
                .Map(dest => dest.AccessToken, src => src.AuthResult.AccessToken);
        }
    }
}