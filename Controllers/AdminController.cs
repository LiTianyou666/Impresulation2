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
        public async Task<IActionResult> Users()
        {
            var users = await _db.Users.AsNoTracking().ToListAsync();
            return Ok(users);
        }

        [HttpGet("logs")]
        public async Task<IActionResult> Logs()
        {
            var logs = await _db.AuditLogs
                .AsNoTracking()
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();

            return Ok(logs);
        }

        [HttpGet("failed-logins")]
        public async Task<IActionResult> FailedLogins()
        {
            var lockedUsers = await _db.Users
                .AsNoTracking()
                .Where(u => u.IsLocked)
                .Select(u => new { u.Username, u.LockedUntil })
                .ToListAsync();

            return Ok(lockedUsers);
        }
    }
}