using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Queries.GetMfaStatus;

public record GetMfaStatusQuery() : IRequest<ErrorOr<MfaStatusResult>>;