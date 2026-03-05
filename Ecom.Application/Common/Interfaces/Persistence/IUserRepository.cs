


using Ecom.Domain.Entities;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Persistence
{
    //Data access only
    public interface IUserRepository
    {
        Task<bool> CheckEmailExistsAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> CheckEmailExistsByOtherUserAsync(string email, int userId, CancellationToken cancellationToken = default);
        Task<AppUser?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<AppUser?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}