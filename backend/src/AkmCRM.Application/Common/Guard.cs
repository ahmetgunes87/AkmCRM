using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;

namespace AkmCRM.Application.Common;

public static class Guard
{
    public static T EnsureFound<T>(this T? entity, string name = "Kayıt")
        where T : class => entity ?? throw new NotFoundException($"{name} bulunamadı.");

    public static void Authorize(bool condition)
    {
        if (!condition)
            throw new AuthorizationException("Bu işlem için yetkiniz yok.");
    }
}
