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
using ErrorOr;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
public class ProfileController : ApiController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ProfileController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpGet("get-profile")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken = default)
    {
        var query = new GetProfileQuery();
        ErrorOr<GetProfileResult> result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            res => Ok(_mapper.Map<GetProfileResponse>(res)),
            errors => Problem(errors)
        );
    }

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var command = _mapper.Map<ChangePasswordCommand>(request);
        ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            res => Ok(_mapper.Map<ChangePasswordResponse>(res)),
            errors => Problem(errors)
        );
    }


    [HttpPut("edit-profile")]
    public async Task<IActionResult> EditProfile([FromBody] EditProfileRequest request, CancellationToken cancellationToken = default)
    {
        var command = _mapper.Map<EditProfileCommand>(request);
        ErrorOr<UserResult> result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            res => Ok(_mapper.Map<EditProfileResponse>(res)),
            errors => Problem(errors)
        );
    }

    [HttpGet("get-qrcode")]
    public async Task<IActionResult> GetQrCode(CancellationToken cancellationToken = default)
    {
        var query = new GetQrCodeQuery();
        ErrorOr<QrCodeResult> result = await _mediator.Send(query, cancellationToken);
        return result.Match(
            res => Ok(_mapper.Map<GetQrCodeResponse>(res)),
            errors => Problem(errors)
        );
    }



    //Enable MFA trong Profile khi đã đăng nhập
    [HttpPut("mfa-enable")]
    public async Task<IActionResult> MfaEnable([FromBody] EnableMfaRequest request, CancellationToken cancellationToken = default)
    {
        var command = _mapper.Map<EnableMfaCommand>(request);
        ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            res => Ok(_mapper.Map<EnableMfaResponse>(res)),
            errors => Problem(errors)
        );
    }

    //Disable MFA trong Profile khi đã đăng nhập
    [HttpPut("mfa-disable")]
    public async Task<IActionResult> MfaDisable([FromBody] DisableMfaRequest request, CancellationToken cancellationToken = default)
    {
        var command = _mapper.Map<DisableMfaCommand>(request);
        ErrorOr<MessageResult> result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            res => Ok(_mapper.Map<DisableMfaResponse>(res)),
            errors => Problem(errors)
        );
    }

    [HttpGet("mfa-status")]
    public async Task<IActionResult> GetMfaStatus(CancellationToken cancellationToken = default)
    {
        var query = new GetMfaStatusQuery();
        ErrorOr<MfaStatusResult> result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            res => Ok(_mapper.Map<GetMfaStatusResponse>(res)),
            errors => Problem(errors)
        );
    }
}