using Ecom.Application.Features.Authentication.Common.Results;
using Ecom.Application.Features.Authentication.Models;
using MediatR;

namespace Ecom.Application.Features.Authentication.Queries;

public record GetGoogleAuthorizationUrlQuery(ClientInfo ClientInfo) : IRequest<GoogleAuthorizationUrlResult>;