using NArchitecture.Core.Security.Hashing;

namespace AkmCRM.Application.Features.Auth;

public static class PasswordService
{
    public static bool Verify(User user, string password) =>
        !string.IsNullOrEmpty(password)
        && user.PasswordHash is { Length: > 0 }
        && HashingHelper.VerifyPasswordHash(password, user.PasswordHash, user.PasswordSalt);

    public static void Set(User user, string password)
    {
        HashingHelper.CreatePasswordHash(password, out byte[] hash, out byte[] salt);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
    }
}
