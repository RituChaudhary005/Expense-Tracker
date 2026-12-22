using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ExpenseTracker.Core;
using ExpenseTracker.Core.Entities;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTracker.Infrastructure;

public class SecurityService : ISecurityService
{
    private readonly string _jwtKey;

    public SecurityService(string jwtKey) { _jwtKey = jwtKey; }

    // Passwords are stored as "salt.hash". The random salt makes two identical passwords look
    // different in the database, and PBKDF2 is deliberately slow so guessing is expensive.
    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Derive(password, salt));
    }

    public bool VerifyPassword(string password, string hash)
    {
        var parts = hash.Split('.');
        var expected = Convert.FromBase64String(parts[1]);
        return CryptographicOperations.FixedTimeEquals(Derive(password, Convert.FromBase64String(parts[0])), expected);
    }

    // The JWT is a signed note saying "this is user 7". The browser sends it with every request.
    public string CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
        var token = new JwtSecurityToken(
            claims: new[] { new Claim("sub", user.Id.ToString()) },
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
}
