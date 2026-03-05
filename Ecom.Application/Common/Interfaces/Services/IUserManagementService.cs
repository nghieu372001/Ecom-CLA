
using Ecom.Domain.Entities;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Services;


// Quản lý người dùng (chủ yếu liên quan đến vai trò, quyền, profile, v.v.)
public interface IUserManagementService
{
    Task<ErrorOr<Success>> AddToRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> RemoveFromRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken = default);
    Task<List<string>> GetRolesAsync(AppUser user, CancellationToken cancellationToken = default);
    Task<bool> IsInRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> SetEmailAsync(AppUser user, string email, CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> SetUserNameAsync(AppUser user, string userName, CancellationToken cancellationToken = default);
}
