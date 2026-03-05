

using Ecom.Application.Common.Results;
using Ecom.Domain.Enums;

namespace Ecom.Application.Features.Profile.Queries.GetProfile;

public record GetProfileResult(UserResult User, IReadOnlyList<string> Roles);