using System.Security.Cryptography;
using NArchitecture.Core.Security.Enums;
using NArchitecture.Core.Security.OtpAuthenticator;
using OtpNet;

namespace AkmCRM.Application.Features.Auth;

public class OtpService(IOtpAuthenticatorRepository otps, IOtpAuthenticatorHelper helper)
{
    public const string Issuer = "AKM CRM";

    public Task<OtpAuthenticator?> FindAsync(int userId, CancellationToken cancellationToken) =>
        otps.GetAsync(x => x.UserId == userId, withDeleted: true, cancellationToken: cancellationToken);

    public async Task<(string Secret, string Uri)> StartAsync(User user, CancellationToken cancellationToken)
    {
        OtpAuthenticator? otp = await FindAsync(user.Id, cancellationToken);
        byte[] secret = await helper.GenerateSecretKey();
        if (otp is null)
            await otps.AddAsync(new OtpAuthenticator { UserId = user.Id, SecretKey = secret }, cancellationToken);
        else
        {
            otp.SecretKey = secret;
            otp.IsVerified = false;
            otp.LastUsedStep = 0;
            await otps.UpdateAsync(otp, cancellationToken);
        }
        string text = await helper.ConvertSecretKeyToString(secret);
        string label = Uri.EscapeDataString($"{Issuer}:{user.Email}");
        return (text, $"otpauth://totp/{label}?secret={text}&issuer={Uri.EscapeDataString(Issuer)}&digits=6&period=30");
    }

    /// <summary>Saat kayması için ±1 adım kabul edilir; kullanılan adım tekrar kullanılamaz.</summary>
    public async Task<bool> VerifyAsync(OtpAuthenticator otp, string? code, CancellationToken cancellationToken)
    {
        if (code is not { Length: 6 } || !code.All(char.IsAsciiDigit))
            return false;
        if (!new Totp(otp.SecretKey).VerifyTotp(code, out long step, new VerificationWindow(1, 1)) || step <= otp.LastUsedStep)
            return false;
        // Aynı kodla eşzamanlı iki giriş olmasın.
        int updated = await otps.Query().Where(x => x.Id == otp.Id && x.LastUsedStep < step)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastUsedStep, step), cancellationToken);
        otp.LastUsedStep = step;
        return updated == 1;
    }

    public Task RemoveAsync(int userId, CancellationToken cancellationToken) =>
        otps.Query().IgnoreQueryFilters().Where(x => x.UserId == userId).ExecuteDeleteAsync(cancellationToken);

    public static bool IsEnabled(User user) => user.AuthenticatorType == AuthenticatorType.Otp;
}
