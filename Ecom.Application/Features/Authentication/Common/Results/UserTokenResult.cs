

using Ecom.Domain.Enums;

namespace Ecom.Application.Features.Authentication.Common.Results
{
    public record UserTokenResult(int UserId, string Email, TokenPurpose Type);
}