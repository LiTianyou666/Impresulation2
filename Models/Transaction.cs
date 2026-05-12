using System.ComponentModel.DataAnnotations;

namespace BankingSecureAPI.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; } = string.Empty; // Deposit/Withdraw
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Signature { get; set; }
    }
}