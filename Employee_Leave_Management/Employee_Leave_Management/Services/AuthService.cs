using Employee_Leave_Management.Data.Context;
using Employee_Leave_Management.Data.Entity;
using System.Security.Cryptography;
using System.Text;

namespace Employee_Leave_Management.Services
{
    public class AuthService
    {
        private readonly UserDbContext _context;
        public AuthService(UserDbContext context)
        {
            _context = context;
        }
        public User Authenticate(string email, string password)
        {
            string normalizedEmail = email.Trim().ToLower();

            string hashedPassword = HashPassword(password);
         
            return _context.Users
                .FirstOrDefault(u => u.Email.Trim().ToLower() == normalizedEmail
                                  && u.IsActive == true);
        }
        private string HashPassword(string password)
        {
            using (var sha512 = SHA512.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha512.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

    }
}
