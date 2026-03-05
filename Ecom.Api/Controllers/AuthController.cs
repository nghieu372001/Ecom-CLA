
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Commands.ConfirmEmail;
using Ecom.Application.Features.Authentication.Commands.DisableMfa;
using Ecom.Application.Features.Authentication.Commands.ForgotPassword;
using Ecom.Application.Features.Authentication.Commands.GoogleCallback;
using Ecom.Application.Features.Authentication.Commands.Login;
using Ecom.Application.Features.Authentication.Commands.Logout;
using Ecom.Application.Features.Authentication.Commands.MfaDisableRequest;
using Ecom.Application.Features.Authentication.Commands.RefreshToken;
using Ecom.Application.Features.Authentication.Commands.Register;
using Ecom.Application.Features.Authentication.Commands.ResendConfirmEmail;
using Ecom.Application.Features.Authentication.Commands.ResetPassword;
using Ecom.Application.Features.Authentication.Commands.VerifyMfa;
using Ecom.Application.Features.Authentication.Common.Results;
using Ecom.Application.Features.Authentication.Models;
using Ecom.Application.Features.Authentication.Queries;
using Ecom.Contracts.Authentication.Requests;
using Ecom.Contracts.Authentication.Responses;
using ErrorOr;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ApiController
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly ICookieService _cookieService;
        public AuthController(IMediator mediator, IMapper mapper, ICookieService cookieService)
        {
            _mediator = mediator;
            _mapper = mapper;
            _cookieService = cookieService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<RegisterCommand>(request);
            // Registration logic here
            ErrorOr<UserResult> authResult = await _mediator.Send(command, cancellationToken);

            return authResult.Match(
                res => Ok(_mapper.Map<RegisterResponse>(res)),
                errors => Problem(errors)
            );
        }

        [HttpPut("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<ConfirmEmailCommand>(request);
            ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res => Ok(_mapper.Map<ConfirmEmailResponse>(res)),
                errors => Problem(errors)
            );
        }

        [HttpPost("resend-confirm-email")]
        public async Task<IActionResult> ResendConfirmEmail([FromBody] ResendConfirmEmailRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<ResendConfirmEmailCommand>(request);
            ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res => Ok(_mapper.Map<ResendConfirmEmailResponse>(res)),
                errors => Problem(errors)
            );
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<LoginCommand>(request);
            var clientInfo = new ClientInfo(
                UserAgent: Request.Headers["User-Agent"].ToString(),
                Ip: HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            );
            command = command with { ClientInfo = clientInfo };
            ErrorOr<LoginResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    switch (res)
                    {
                        case LoginResult.Authenticated auth:
                            _cookieService.SetRefreshTokenCookie(auth.Data.RefreshToken);

                            return Ok(_mapper.Map<LoginResponse.Authenticated>(auth));

                        case LoginResult.MfaRequired mfa:
                            return Ok(_mapper.Map<LoginResponse.MfaRequired>(mfa));

                        default:
                            throw new InvalidOperationException();
                    }
                },
                errors =>
                {
                    _cookieService.RemoveRefreshTokenCookie();
                    return Problem(errors);
                }
            );
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken = default)
        {
            var command = new RefreshTokenCommand(Token: _cookieService.GetRefreshTokenCookie());
            ErrorOr<AuthenticatedResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    _cookieService.SetRefreshTokenCookie(res.RefreshToken);
                    return Ok(_mapper.Map<RefreshTokenResponse>(res));
                },
                errors =>
                {
                    _cookieService.RemoveRefreshTokenCookie();
                    return Problem(errors);
                }
            );
        }


        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken = default)
        {
            var refreshToken = _cookieService.GetRefreshTokenCookie();
            var accessToken = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
            var command = new LogoutCommand(accessToken, refreshToken);
            await _mediator.Send(command, cancellationToken);
            _cookieService.RemoveRefreshTokenCookie();
            return NoContent();
        }


        //Khi đăng nhập với MFA, sẽ return ra mfaToken, kết hợp với OTP để đăng nhập
        [HttpPost("mfa-verify")]
        public async Task<IActionResult> MfaVerify([FromBody] VerifyMfaRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<VerifyMfaCommand>(request);
            var clientInfo = new ClientInfo(
                 UserAgent: Request.Headers["User-Agent"].ToString(),
                 Ip: HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
             );
            command = command with { ClientInfo = clientInfo };
            ErrorOr<AuthenticatedResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    _cookieService.SetRefreshTokenCookie(res.RefreshToken);
                    return Ok(_mapper.Map<VerifyMfaResponse>(res));
                },
                errors =>
                {
                    _cookieService.RemoveRefreshTokenCookie();
                    return Problem(errors);
                }
            );
        }

        [HttpPost("mfa-disable-request")]
        public async Task<IActionResult> MfaDisableRequest([FromBody] MfaDisableRequestRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<MfaDisableRequestCommand>(request);
            ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    return Ok(_mapper.Map<MfaDisableRequestResponse>(res));
                },
                errors =>
                {
                    return Problem(errors);
                }
            );
        }

        [HttpPost("mfa-disable")]
        public async Task<IActionResult> MfaDisable([FromBody] DisableMfaRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<DisableMfaCommand>(request);
            ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    return Ok(_mapper.Map<DisableMfaResponse>(res));
                },
                errors =>
                {
                    return Problem(errors);
                }
            );
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<ForgotPasswordCommand>(request);
            ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    return Ok(_mapper.Map<ForgotPasswordResponse>(res));
                },
                errors =>
                {
                    return Problem(errors);
                }
            );
        }

        [HttpPut("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken = default)
        {
            var command = _mapper.Map<ResetPasswordCommand>(request);
            ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    return Ok(_mapper.Map<ResetPasswordResponse>(res));
                },
                errors =>
                {
                    return Problem(errors);
                }
            );
        }

        //Đăng nhập bằng Google. Lấy link để redirect user đến trang đăng nhập của Google, sau khi đăng nhập bằng Google thành công sẽ callback về endpoint [HttpGet("google-callback")] để xử lý.
        [HttpGet("google-link")]
        public async Task<IActionResult> GetGoogleAuthorizationUrl(CancellationToken cancellationToken = default)
        {
            var clientInfo = new ClientInfo(
                UserAgent: Request.Headers["User-Agent"].ToString(),
                Ip: HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
            );
            var query = new GetGoogleAuthorizationUrlQuery(clientInfo);
            GoogleAuthorizationUrlResult result = await _mediator.Send(query, cancellationToken);

            return Ok(_mapper.Map<GetGoogleAuthorizationUrlResponse>(result));
        }

        [HttpGet("google-callback")]
        public async Task<IActionResult> GoogleCallback([FromQuery] string code, [FromQuery] string state, CancellationToken cancellationToken = default)
        {
            var command = new GoogleCallbackCommand(code, state);
            ErrorOr<GoogleOAuthResult> result = await _mediator.Send(command, cancellationToken);

            return result.Match(
                res =>
                {
                    _cookieService.SetRefreshTokenCookie(res.AuthResult.RefreshToken);
                    return Ok(_mapper.Map<GoogleCallbackResponse>(res.AuthResult));
                },
                errors =>
                {
                    _cookieService.RemoveRefreshTokenCookie();
                    return Problem(errors);
                }
            );
        }
    }
}