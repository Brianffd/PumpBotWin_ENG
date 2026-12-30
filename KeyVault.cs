using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PumpBot;

/// <summary>개인키를 비밀번호로 암호화해서 저장 (PBKDF2-SHA256 + AES-256-GCM). 비밀번호는 어디에도 저장하지 않습니다.</summary>
public static class KeyVault
{
    private const int Iterations = 600_000;
    private sealed record Box(byte[] Salt, byte[] Nonce, byte[] Tag, byte[] Data);

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);

    public static void Save(string path, string privateKey, string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16), nonce = RandomNumberGenerator.GetBytes(12), tag = new byte[16];
        byte[] plain = Encoding.UTF8.GetBytes(privateKey), data = new byte[plain.Length], key = Derive(password, salt);
        using (var aes = new AesGcm(key, tag.Length)) aes.Encrypt(nonce, plain, data, tag);
        CryptographicOperations.ZeroMemory(key);
        CryptographicOperations.ZeroMemory(plain);
        File.WriteAllText(path, JsonSerializer.Serialize(new Box(salt, nonce, tag, data)));
    }

    /// <summary>비밀번호가 틀리거나 파일이 바뀌었으면 CryptographicException</summary>
    public static string Load(string path, string password)
    {
        var box = JsonSerializer.Deserialize<Box>(File.ReadAllText(path)) ?? throw new InvalidDataException("The saved file is empty.");
        byte[] key = Derive(password, box.Salt), plain = new byte[box.Data.Length];
        using (var aes = new AesGcm(key, box.Tag.Length)) aes.Decrypt(box.Nonce, box.Data, box.Tag, plain);
        CryptographicOperations.ZeroMemory(key);
        string result = Encoding.UTF8.GetString(plain);
        CryptographicOperations.ZeroMemory(plain);
        return result;
    }
}
