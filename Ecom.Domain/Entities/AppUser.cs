using Ecom.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Ecom.Domain.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string AvatarUrl { get; set; } = string.Empty;
        public UserStatus Status { get; set; } = UserStatus.Active;
        public ICollection<RefreshToken> RefreshTokens { get; set; } = null!;
        public ICollection<Device> Devices { get; set; } = null!;

        public ICollection<Permission> CreatedPermissions { get; set; } = null!;
        public ICollection<Permission> UpdatedPermissions { get; set; } = null!;
        public ICollection<Permission> DeletedPermissions { get; set; } = null!;

        public int? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }
        public ICollection<AppUser> CreatedUsers { get; set; } = null!;

        public int? UpdatedById { get; set; }
        public AppUser? UpdatedBy { get; set; }
        public ICollection<AppUser> UpdatedUsers { get; set; } = null!;

        public int? DeletedById { get; set; }
        public AppUser? DeletedBy { get; set; }
        public ICollection<AppUser> DeletedUsers { get; set; } = null!;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

    }
}