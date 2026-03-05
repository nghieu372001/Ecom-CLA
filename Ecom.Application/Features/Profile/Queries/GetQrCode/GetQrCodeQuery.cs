

using Ecom.Application.Common.Results;
using ErrorOr;
using MediatR;

namespace Ecom.Application.Features.Profile.Queries.GetQrCode;

public record GetQrCodeQuery() : IRequest<ErrorOr<QrCodeResult>>;