using BankingSecureAPI.Data;
using BankingSecureAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using OtpNet;

namespace BankingSecureAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;

        public AuthController(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _cfg = cfg;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (_db.Users.Any(u => u.Username == user.Username))
                return BadRequest("Username exists");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash, 12);
            user.Role = "Customer";
            user.FailedLoginAttempts = 0;
            user.IsLocked = false;

            var key = KeyGeneration.GenerateRandomKey(20);
            user.MfaSecret = Base32Encoding.ToString(key);
            _db.Users.Add(user);
            _db.SaveChanges();
            return Ok("Registered");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == login.Username);
            if (user == null)
                return Unauthorized();

            if (user.IsLocked && user.LockedUntil > DateTime.UtcNow)
                return BadRequest("Account locked");

            if (!BCrypt.Net.BCrypt.Verify(login.PasswordHash, user.PasswordHash))
            {
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= 5)
                {
                    user.IsLocked = true;
                    user.LockedUntil = DateTime.UtcNow.AddMinutes(15);
                }
                _db.SaveChanges();
                return Unauthorized();
            }

            user.FailedLoginAttempts = 0;
            user.LockedUntil = null;
            user.IsLocked = false;
            _db.SaveChanges();

            var log = new AuditLog
            {
                Username = user.Username,
                Action = "LOGIN",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
                Timestamp = DateTime.UtcNow
            };

            var logData = $"{log.Username}{log.Action}{log.Timestamp}{log.IpAddress}";
            log.Hash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(logData)));
            _db.AuditLogs.Add(log);
            _db.SaveChanges();

            var token = GenerateJwt(user);
            return Ok(new { token });
        }

        [HttpGet("mfa-secret")]
        public IActionResult GetMfaSecret(string username)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return NotFound();
            return Ok(new { user.MfaSecret });
        }

        [HttpPost("verify-mfa")]
        public IActionResult VerifyMfa(string username, string code)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null || string.IsNullOrEmpty(user.MfaSecret))
                return Unauthorized();

            var totp = new Totp(Base32Encoding.ToBytes(user.MfaSecret));
            bool valid = totp.VerifyTotp(code, out _, new VerificationWindow(2, 2));

            if (!valid) return Unauthorized();
            var token = GenerateJwt(user);
            return Ok(new { token });
        }

        [HttpPost("request-password-reset")]
        public IActionResult RequestReset(string username)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return Ok("If exists, token sent");

            var token = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
            user.ResetToken = token;
            user.ResetExpiry = DateTime.UtcNow.AddHours(1);
            _db.SaveChanges();

            return Ok(new { token });
        }

        [HttpPost("reset-password")]
        public IActionResult ResetPassword(string token, string newPassword)
        {
            var user = _db.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetExpiry > DateTime.UtcNow);
            if (user == null) return BadRequest("Invalid or expired");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.ResetToken = null;
            user.ResetExpiry = null;
            _db.SaveChanges();
            return Ok("Password reset");
        }

        private string GenerateJwt(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            string secretKey = _cfg["Jwt:SigningKey"] ?? "";
            if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32)
            {
                secretKey = "MySecureKey_123456789012345678901234567890";
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _cfg["Jwt:Issuer"],
                audience: _cfg["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: cred);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}