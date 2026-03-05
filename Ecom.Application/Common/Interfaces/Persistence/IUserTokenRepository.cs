using Ecom.Domain.Entities;
using Ecom.Domain.Enums;

namespace Ecom.Application.Common.Interfaces.Persistence
{
  public interface IUserTokenRepository
  {
    Task<AppUserToken?> FindVerificationCodeAsync(int userId, TokenPurpose type, CancellationToken cancellationToken = default);
    void Add(AppUserToken verificationCode);
    void Remove(AppUserToken verificationCode);
  }
}

