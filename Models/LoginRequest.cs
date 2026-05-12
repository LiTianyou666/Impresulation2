namespace BankingSecureAPI.Models
{
 
    public class LoginRequest
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
    }
}