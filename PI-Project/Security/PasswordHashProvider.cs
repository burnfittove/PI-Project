using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace PI_Project.Security;

public static class PasswordHashProvider
{
    public static string GetSalt()
    {
        var salt = RandomNumberGenerator.GetBytes(128 / 8);
        return Convert.ToBase64String(salt);
    }
    
    public static string GetHash(string password)
    {
        var salt = Convert.FromBase64String(GetSalt());

        var hash = KeyDerivation.Pbkdf2(
            password, 
            salt, 
            KeyDerivationPrf.HMACSHA256, 
            131072,
            256 / 8);

        return Convert.ToBase64String(hash);
    }
}