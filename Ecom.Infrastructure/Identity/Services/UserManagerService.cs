

using Ecom.Application.Common.Interfaces.Services;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using ErrorOr;
using Microsoft.AspNetCore.Identity;

namespace Ecom.Infrastructure.Identity.Services;

public class UserManagerService : IUserManagementService
{
    private readonly UserManager<AppUser> _userManager;
    public UserManagerService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }
    public async Task<ErrorOr<Success>> AddToRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.AddToRoleAsync(user, roleName);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<List<string>> GetRolesAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        return await _userManager.GetRolesAsync(user) as List<string> ?? new List<string>();
    }

    public async Task<bool> IsInRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken = default)
    {
        return await _userManager.IsInRoleAsync(user, roleName);
    }

    public async Task<ErrorOr<Success>> RemoveFromRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.RemoveFromRoleAsync(user, roleName);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<ErrorOr<Success>> SetEmailAsync(AppUser user, string email, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.SetEmailAsync(user, email);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }

    public async Task<ErrorOr<Success>> SetUserNameAsync(AppUser user, string userName, CancellationToken cancellationToken = default)
    {
        var result = await _userManager.SetUserNameAsync(user, userName);
        if (result.Succeeded)
        {
            return Result.Success;
        }
        return result.Errors.Select(e => Error.Validation(code: e.Code, description: e.Description)).ToList();
    }
}
