

namespace Ecom.Infrastructure.Identity.Options
{
    public class LockoutSettings
    {
        public const string SectionName = "LockoutSettings";
        public int MaxFailedAccessAttempts { get; set; }
        public int LockoutDurationInDays { get; set; }
    }
}