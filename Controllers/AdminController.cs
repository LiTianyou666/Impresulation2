using BankingSecureAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingSecureAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] 
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("users")]
        public IActionResult Users()
        {
            return Ok(_db.Users.ToList());
        }

        [HttpGet("logs")]
        public IActionResult Logs()
        {
            return Ok(_db.AuditLogs.OrderByDescending(l => l.Timestamp).ToList());
        }

        [HttpGet("failed-logins")]
        public IActionResult FailedLogins()
        {
            var locked = _db.Users
                .Where(u => u.IsLocked)
                .Select(u => new { u.Username, u.LockedUntil })
                .ToList();

            return Ok(locked);
        }
    }
}