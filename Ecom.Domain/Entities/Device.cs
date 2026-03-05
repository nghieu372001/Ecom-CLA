

namespace Ecom.Domain.Entities
{
    public class Device
    {
        public Guid Id { get; set; }
        public int UserId { get; set; }
        public AppUser User { get; set; } = null!;
        public string UserAgent { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
        public DateTime LastActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = null!;
    }
}