using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Domain.Errors;
using ErrorOr;
using MapsterMapper;
using MediatR;

namespace Ecom.Application.Features.Profile.Queries.GetProfile;

public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, ErrorOr<GetProfileResult>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserManagementService _userManagementService;
    private readonly ICurrentUserService _currentUser;

    public GetProfileQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUser, IUserManagementService userManagementService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUser = currentUser;
        _userManagementService = userManagementService;
    }

    public async Task<ErrorOr<GetProfileResult>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByIdAsync(_currentUser.UserId, cancellationToken);
        if (user is null) return DomainErrors.User.NotFound;

        var roles = await _userManagementService.GetRolesAsync(user, cancellationToken);
        var userResult = _mapper.Map<UserResult>(user);

        return new GetProfileResult(userResult, roles);
    }
}