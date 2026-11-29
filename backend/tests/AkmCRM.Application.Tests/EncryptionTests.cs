using System.Security.Cryptography;
using AkmCRM.Persistence.Security;
using Xunit;

namespace AkmCRM.Application.Tests;

public class EncryptionTests
{
    public EncryptionTests() => FieldEncryption.Configure(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));

    [Fact]
    public void Text_round_trip_uses_a_new_nonce_each_time()
    {
        string first = FieldEncryption.Encrypt("TR00 şifreli"), second = FieldEncryption.Encrypt("TR00 şifreli");
        Assert.NotEqual(first, second);
        Assert.True(FieldEncryption.IsEncrypted(first));
        Assert.Equal("TR00 şifreli", FieldEncryption.Decrypt(first));
    }

    [Fact]
    public void Plain_values_are_still_readable_before_migration()
    {
        Assert.Equal("12345678901", FieldEncryption.Decrypt("12345678901"));
        Assert.Equal(40000.5m, (decimal)FieldEncryption.Money.ConvertFromProvider("40000.50")!);
    }

    [Fact]
    public void Tampered_value_or_wrong_key_is_rejected()
    {
        string value = FieldEncryption.Encrypt("gizli");
        FieldEncryption.Configure(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        Assert.ThrowsAny<CryptographicException>(() => FieldEncryption.Decrypt(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a2lzYQ==")]
    public void Invalid_key_stops_the_application(string key) => Assert.Throws<InvalidOperationException>(() => FieldEncryption.Configure(key));

    [Fact]
    public void Longest_values_fit_their_columns()
    {
        Assert.True(FieldEncryption.Encrypt(new string('1', 32)).Length <= 200);
        Assert.True(FieldEncryption.Encrypt(new byte[20]).Length <= 128);
    }
}
