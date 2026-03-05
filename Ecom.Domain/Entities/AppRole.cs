using Microsoft.AspNetCore.Identity;

namespace Ecom.Domain.Entities
{
    public class AppRole : IdentityRole<int>
    {
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public ICollection<Permission> Permissions { get; set; } = null!;

        public int? CreatedById { get; set; }
        public AppUser? CreatedBy { get; set; }
        public int? UpdatedById { get; set; }
        public AppUser? UpdatedBy { get; set; }
        public int? DeletedById { get; set; }
        public AppUser? DeletedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

    }
}