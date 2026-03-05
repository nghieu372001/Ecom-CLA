

using Ecom.Domain.Entities;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Services;

// Xác định danh tính người dùng (chủ yếu liên quan đến xác thực mật khẩu, quản lý tài khoản, v.v.)
public interface IIdentityService
{
    Task<ErrorOr<Created>> CreateUserAsync(AppUser user, string password, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> ValidateUserPasswordAsync(AppUser user, string password, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> ChangePasswordAsync(AppUser user, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> RemovePasswordAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> AddPasswordAsync(AppUser user, string newPassword, CancellationToken cancellationToken = default);
    Task<int> GetAccessFailedCountAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> ResetAccessFailedCountAsync(AppUser user, CancellationToken cancellationToken = default);
}
