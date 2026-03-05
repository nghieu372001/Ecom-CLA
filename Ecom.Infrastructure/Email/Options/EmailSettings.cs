

namespace Ecom.Infrastructure.Email.Options
{
    public class EmailSettings
    {
        public const string SectionName = "EmailSettings";
        public string SmtpServer { get; init; } = null!;
        public int Port { get; init; }
        public string SenderName { get; init; } = null!;
        public string SenderEmail { get; init; } = null!;
        public string Username { get; init; } = null!;
        public string Password { get; init; } = null!;
    }
}