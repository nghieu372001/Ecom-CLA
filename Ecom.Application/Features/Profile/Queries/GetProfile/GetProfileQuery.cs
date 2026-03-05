using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Queries.GetProfile;

public record GetProfileQuery() : IRequest<ErrorOr<GetProfileResult>>;