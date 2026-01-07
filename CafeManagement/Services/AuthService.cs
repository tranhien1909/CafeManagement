using CafeManagement.Data;
using CafeManagement.Models;
using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.Services
{
    public class AuthService
    {
        private readonly CafeDbContext _context;

        public AuthService(CafeDbContext context)
        {
            _context = context;
        }

        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public static bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }

        public User? Authenticate(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.IsActive);
            if (user == null) return null;

            if (VerifyPassword(password, user.PasswordHash))
            {
                return user;
            }

            return null;
        }

        public User? GetUserByUsernameOrEmail(string usernameOrEmail)
        {
            return _context.Users.FirstOrDefault(u => 
                (u.Username == usernameOrEmail || u.Email == usernameOrEmail) && u.IsActive);
        }

        public bool CreateUser(User user)
        {
            try
            {
                user.PasswordHash = HashPassword(user.PasswordHash); // Password is passed as plain text, then hashed
                user.CreatedAt = DateTime.Now;
                _context.Users.Add(user);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UsernameExists(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}



