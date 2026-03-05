
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Queries.GetQrCode;

public class GetQrCodeQueryHandler : IRequestHandler<GetQrCodeQuery, ErrorOr<QrCodeResult>>
{
    private readonly IMfaService _mfaService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    public GetQrCodeQueryHandler(IMfaService mfaService, ICurrentUserService currentUserService, IUnitOfWork unitOfWork)
    {
        _mfaService = mfaService;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }
    public async Task<ErrorOr<QrCodeResult>> Handle(GetQrCodeQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUserService.UserId);
        if (user is null) return DomainErrors.User.NotFound;
        var qrCode = _mfaService.GenerateQrCode(user.Email!);
        return new QrCodeResult(qrCode.Secret, qrCode.Uri);
    }
}