

using Ecom.Domain.Enums;

namespace Ecom.Domain.Entities
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public HttpMethodType? Method { get; set; } = null;
        public string Module { get; set; } = string.Empty;
        public ICollection<AppRole> Roles { get; set; } = null!;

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