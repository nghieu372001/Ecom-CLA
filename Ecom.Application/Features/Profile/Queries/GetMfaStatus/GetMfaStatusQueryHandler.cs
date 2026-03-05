
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Queries.GetMfaStatus;

public class GetMfaStatusQueryHandler : IRequestHandler<GetMfaStatusQuery, ErrorOr<MfaStatusResult>>
{
    private readonly IMfaService _mfaService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    public GetMfaStatusQueryHandler(IMfaService mfaService, ICurrentUserService currentUserService, IUnitOfWork unitOfWork)
    {
        _mfaService = mfaService;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }
    public async Task<ErrorOr<MfaStatusResult>> Handle(GetMfaStatusQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUserService.UserId, cancellationToken);
        if (user is null) return DomainErrors.User.NotFound;

        var isMfaEnabled = await _mfaService.GetTwoFactorEnabledAsync(user, cancellationToken);
        return new MfaStatusResult(IsMfaEnabled: isMfaEnabled);
    }
}