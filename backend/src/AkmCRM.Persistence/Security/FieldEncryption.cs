using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AkmCRM.Persistence.Security;

/// <summary>
/// Hassas kolonlar için AES-256-GCM. Anahtar Encryption:Key ayarından gelir (32 bayt, base64).
/// ANAHTAR KAYBEDİLİRSE VERİ GERİ GETİRİLEMEZ. Öneki olmayan değerler düz metin kabul edilir (geçiş dönemi).
/// </summary>
public static class FieldEncryption
{
    private const string Prefix = "enc1:";
    private const int NonceSize = 12, TagSize = 16;
    private static byte[]? _key;

    public static void Configure(string? base64Key)
    {
        byte[] key = string.IsNullOrWhiteSpace(base64Key) ? [] : Convert.FromBase64String(base64Key);
        if (key.Length != 32)
            throw new InvalidOperationException("Encryption:Key 32 baytlık base64 bir anahtar olmalıdır (ortam değişkeni: Encryption__Key).");
        _key = key;
    }

    private static byte[] Key => _key ?? throw new InvalidOperationException("Encryption:Key yapılandırılmadı.");

    public static bool IsEncrypted(string value) => value.StartsWith(Prefix, StringComparison.Ordinal);

    public static string Encrypt(string value) => Prefix + Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(value)));

    public static string Decrypt(string value) =>
        IsEncrypted(value) ? Encoding.UTF8.GetString(Decrypt(Convert.FromBase64String(value[Prefix.Length..]))) : value;

    public static byte[] Encrypt(byte[] plain)
    {
        byte[] result = new byte[NonceSize + plain.Length + TagSize];
        Span<byte> nonce = result.AsSpan(0, NonceSize);
        RandomNumberGenerator.Fill(nonce);
        using AesGcm aes = new(Key, TagSize);
        aes.Encrypt(nonce, plain, result.AsSpan(NonceSize, plain.Length), result.AsSpan(NonceSize + plain.Length));
        return result;
    }

    public static byte[] Decrypt(byte[] data)
    {
        int length = data.Length - NonceSize - TagSize;
        byte[] plain = new byte[length];
        using AesGcm aes = new(Key, TagSize);
        aes.Decrypt(data.AsSpan(0, NonceSize), data.AsSpan(NonceSize, length), data.AsSpan(NonceSize + length), plain);
        return plain;
    }

    public static readonly ValueConverter<string, string> Text = new(x => Encrypt(x), x => Decrypt(x));

    public static readonly ValueConverter<decimal, string> Money =
        new(x => Encrypt(x.ToString(CultureInfo.InvariantCulture)), x => decimal.Parse(Decrypt(x), CultureInfo.InvariantCulture));

    public static readonly ValueConverter<byte[], byte[]> Bytes = new(x => Encrypt(x), x => Decrypt(x));
}
