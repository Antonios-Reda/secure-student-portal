using System.Security.Cryptography;
using System.Text;

namespace SecureStudentPortal.Api.Services;

/// <summary>
/// AES-256-GCM encryption for one sensitive field (the student's national ID).
///
/// Layout of the stored value (base64 of):
///   [ 12 bytes nonce ][ ciphertext ][ 16 bytes authentication tag ]
///
/// GCM is an "authenticated" mode: if even one bit of the ciphertext is changed,
/// decryption throws instead of returning garbage.
/// </summary>
public class EncryptionService
{
    private const int NonceSize = 12;   // 96 bits, the recommended size for GCM
    private const int TagSize = 16;     // 128-bit authentication tag

    private readonly byte[] _key;

    public EncryptionService(KeyProvider keyProvider)
    {
        _key = keyProvider.Key;
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            throw new ArgumentException("Nothing to encrypt.", nameof(plainText));

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var cipherBytes = new byte[plainBytes.Length];
        var tag = new byte[TagSize];

        using var aes = new AesGcm(_key, TagSize);
        aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

        var result = new byte[NonceSize + cipherBytes.Length + TagSize];
        Buffer.BlockCopy(nonce, 0, result, 0, NonceSize);
        Buffer.BlockCopy(cipherBytes, 0, result, NonceSize, cipherBytes.Length);
        Buffer.BlockCopy(tag, 0, result, NonceSize + cipherBytes.Length, TagSize);

        return Convert.ToBase64String(result);
    }

    public string Decrypt(string storedValue)
    {
        if (string.IsNullOrEmpty(storedValue))
            return string.Empty;

        var raw = Convert.FromBase64String(storedValue);
        if (raw.Length < NonceSize + TagSize)
            throw new CryptographicException("The encrypted value is too short to be valid.");

        var nonce = new byte[NonceSize];
        var tag = new byte[TagSize];
        var cipherBytes = new byte[raw.Length - NonceSize - TagSize];

        Buffer.BlockCopy(raw, 0, nonce, 0, NonceSize);
        Buffer.BlockCopy(raw, NonceSize, cipherBytes, 0, cipherBytes.Length);
        Buffer.BlockCopy(raw, NonceSize + cipherBytes.Length, tag, 0, TagSize);

        var plainBytes = new byte[cipherBytes.Length];
        using var aes = new AesGcm(_key, TagSize);
        aes.Decrypt(nonce, cipherBytes, tag, plainBytes);   // throws if the data was tampered with

        return Encoding.UTF8.GetString(plainBytes);
    }

    /// <summary>Shows only the last 4 digits: **********1234. Used for the admin view.</summary>
    public static string Mask(string value) =>
        string.IsNullOrEmpty(value) || value.Length <= 4
            ? new string('*', 8)
            : new string('*', value.Length - 4) + value[^4..];
}
