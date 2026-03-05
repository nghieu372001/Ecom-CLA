

using Ecom.Domain.Entities;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Persistence
{
    public interface IRoleRepository
    {
        Task<AppRole?> GetRole(string roleName, CancellationToken cancellationToken = default);
    }
}