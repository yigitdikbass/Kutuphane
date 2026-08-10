using System.Security.Cryptography;
using System.Text;

namespace Core.Security.Hashing;

public static class HashingHelper
{
    public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using (var hmac = new HMACSHA512())
        {
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
    {
        using var hmac = new HMACSHA512(passwordSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        // KRİTİK: Byte byte, ilk farkta duran bir karşılaştırma "timing attack"e
        // açıktır — yanlış şifre denemesinde geçen süre, doğru şifreye ne kadar
        // "yakın" olduğuna sızabilir. FixedTimeEquals her zaman aynı sürede
        // çalışır, bu sızıntıyı kapatır.
        return CryptographicOperations.FixedTimeEquals(computedHash, passwordHash);
    }
}