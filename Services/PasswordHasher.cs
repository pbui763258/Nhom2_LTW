using System.Security.Cryptography;
namespace ChronoWatch.Services;

public static class PasswordHasher
{
    private const int Iterations = 210_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// "Dấu vân tay" ngắn của chuỗi băm đang lưu trong DB. Gắn vào cookie đăng nhập: đổi mật khẩu thì dấu vân tay đổi,
    /// cookie cũ (ở máy khác, hoặc của kẻ đã lấy được phiên) không còn khớp và bị hủy. Không thể suy ngược ra mật khẩu.
    /// </summary>
    public static string Stamp(string matKhauHash) =>
        Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(matKhauHash)))[..16];

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out var iter)) return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iter, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);   // so sánh thời gian cố định
        }
        catch (FormatException) 
        { 
            return false;
        }
    }
}
