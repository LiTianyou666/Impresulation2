namespace BankingSecureAPI.Models
{
    // 老师强制要求：不可篡改审计日志
    public class AuditLog
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string IpAddress { get; set; } = string.Empty;
        public string? Hash { get; set; }
    }
}