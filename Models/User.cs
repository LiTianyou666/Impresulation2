using System.ComponentModel.DataAnnotations;

namespace BankingSecureAPI.Models
{
    // 老师要求的用户表
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "Customer"; // Customer/Teller/Admin

        public int FailedLoginAttempts { get; set; } = 0;
        public bool IsLocked { get; set; } = false;
        public DateTime? LockedUntil { get; set; }
        public string? MfaSecret { get; set; } // MFA双因素
        public decimal Balance { get; set; } = 0; // 账户余额
        public string? ResetToken { get; set; }
        public DateTime? ResetExpiry { get; set; }

    }
}