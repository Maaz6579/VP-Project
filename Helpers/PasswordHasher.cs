using System;
using System.Security.Cryptography;
using System.Text;

namespace AirbnbBookingApp.Helpers
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + "aish-o-araam-salt"));
            return Convert.ToBase64String(bytes);
        }
    }
}
