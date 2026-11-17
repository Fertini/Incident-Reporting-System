
using System.Security.Cryptography;
using System.Text;

namespace SecureIncidentReportingSystem.Services
{
    public class PasswordResetService
    {
        public string GenerateToken()
        {
            byte[] tokenBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(tokenBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        public string HashToken(string token)
        {
            byte[] tokenBytes = Encoding.UTF8.GetBytes(token);
            byte[] hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }

        public bool TokenMatches(string token, string storedHash)
        {
            byte[] suppliedHash = Encoding.UTF8.GetBytes(HashToken(token));
            byte[] databaseHash = Encoding.UTF8.GetBytes(storedHash);

            return CryptographicOperations.FixedTimeEquals(
                suppliedHash, databaseHash);
        }

        public string GenerateResetLink(
            string baseUrl,
            string email,
            string token)
        {
            return $"{baseUrl}/Account/ResetPassword?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
        }
    }
}
