
using Microsoft.AspNetCore.Identity;

namespace Ecom.Domain.Entities
{
    //Bảng AspNetUserTokens
    public class AppUserToken : IdentityUserToken<int>
    {
        public DateTime? Expires { get; set; } = null;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}