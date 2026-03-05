using Ecom.Application.Common.Interfaces.Services;
using Ecom.Domain.Entities;
using Ecom.Domain.Errors;
using Ecom.Infrastructure.Identity.Options;
using ErrorOr;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure.Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly LockoutSettings _lockoutSettings;

    public IdentityService(UserManager<AppUser> userManager, IOptions<LockoutSettings> lockoutSettings)
    {
        _userManager = userManager;
        _lockoutSettings = lockoutSettings.Value;
    }
    public async Task<ErrorOr<Success>> ChangePasswordAsync(AppUser user, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<ErrorOr<Created>> CreateUserAsync(AppUser user, string password, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            return Result.Created;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<int> GetAccessFailedCountAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        return await _userManager.GetAccessFailedCountAsync(user);
    }

    public async Task<ErrorOr<Success>> ResetAccessFailedCountAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.ResetAccessFailedCountAsync(user);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<ErrorOr<Success>> ValidateUserPasswordAsync(AppUser user, string password, CancellationToken cancellationToken = default)
    {
        if (await IsLockedOutAsync(user))
        {
            return DomainErrors.Authentication.LockedOut(user.LockoutEnd?.UtcDateTime ?? DateTime.UtcNow.AddDays(_lockoutSettings.LockoutDurationInDays));
        }
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isPasswordValid)
        {
            //Nếu mật khẩu không hợp lệ, tăng số lần đăng nhập thất bại
            await _userManager.AccessFailedAsync(user);
            if (await IsLockedOutAsync(user))
            {
                return DomainErrors.Authentication.LockedOut(user.LockoutEnd?.UtcDateTime ?? DateTime.UtcNow.AddDays(_lockoutSettings.LockoutDurationInDays));
            }
            int remainingAttempts = _lockoutSettings.MaxFailedAccessAttempts - user.AccessFailedCount;
            return DomainErrors.Authentication.InvalidPassword(remainingAttempts);
        }

        user.LockoutEnd = null; // Reset lockout end time on successful login
        await _userManager.ResetAccessFailedCountAsync(user);
        return Result.Success;
    }


    #region private methods
    private async Task<bool> IsLockedOutAsync(AppUser user)
    {
        //Nếu LockoutEnabled = 1 và LockoutEnd is not null và LockoutEnd > DateTime.UtcNow
        return await _userManager.IsLockedOutAsync(user);
    }
    #endregion

    public async Task<ErrorOr<Success>> RemovePasswordAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.RemovePasswordAsync(user);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<ErrorOr<Success>> AddPasswordAsync(AppUser user, string newPassword, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.AddPasswordAsync(user, newPassword);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }
}
