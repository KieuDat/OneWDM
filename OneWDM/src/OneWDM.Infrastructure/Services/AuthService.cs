using OneWDM.Application.Interfaces;
using BCrypt.Net;

namespace OneWDM.Infrastructure.Services;

public class AuthService : IAuthService
{
    public string HashPassword(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password);

    public bool VerifyPassword(string password, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(password, hash); }
        catch { return false; }
    }

    public bool VerifyPasswordSHA(string password, string sha256Hash)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        var hashStr = Convert.ToHexString(hash).ToLower();
        return hashStr == sha256Hash?.ToLower();
    }
}
