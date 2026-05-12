using BankingSecureAPI.Data;
using BankingSecureAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BankingSecureAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TransactionsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("deposit")]
        public IActionResult Deposit([FromBody] decimal amount)
        {
            if (amount <= 0) return BadRequest("Invalid amount");

            var user = GetCurrentUser();
            user.Balance += amount;

            var tran = new Transaction
            {
                UserId = user.Id,
                Type = "Deposit",
                Amount = amount,
                Timestamp = DateTime.UtcNow
            };

            var signData = $"{user.Id}{tran.Type}{tran.Amount}{tran.Timestamp}";
            var signature = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(signData)));
            tran.Signature = signature;

            _db.Transactions.Add(tran);

            _db.AuditLogs.Add(new AuditLog
            {
                Username = user.Username,
                Action = $"DEPOSIT {amount}",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                Timestamp = DateTime.UtcNow
            });

            _db.SaveChanges();
            return Ok(new { user.Balance, signature });
        }

        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] decimal amount)
        {
            if (amount <= 0) return BadRequest("Invalid amount");

            var user = GetCurrentUser();
            if (user.Balance < amount) return BadRequest("Insufficient balance");

            user.Balance -= amount;

            var tran = new Transaction
            {
                UserId = user.Id,
                Type = "Withdraw",
                Amount = amount,
                Timestamp = DateTime.UtcNow
            };

            var signData = $"{user.Id}{tran.Type}{tran.Amount}{tran.Timestamp}";
            var signature = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(signData)));
            tran.Signature = signature;

            _db.Transactions.Add(tran);

            _db.AuditLogs.Add(new AuditLog
            {
                Username = user.Username,
                Action = $"WITHDRAW {amount}",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                Timestamp = DateTime.UtcNow
            });

            _db.SaveChanges();
            return Ok(new { user.Balance, signature });
        }

        [HttpGet("history")]
        public IActionResult History()
        {
            var user = GetCurrentUser();
            var records = _db.Transactions
                .Where(t => t.UserId == user.Id)
                .OrderByDescending(t => t.Timestamp)
                .ToList();

            return Ok(records);
        }

        private User GetCurrentUser()
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            return _db.Users.First(u => u.Username == username);
        }
    }
}