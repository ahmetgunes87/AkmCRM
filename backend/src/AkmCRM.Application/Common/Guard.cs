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

    /// <summary>Kayıt sahibi, onaylanmamış veya ödenmemiş kaydını düzenleyebilir.</summary>
    public static void OwnerCanEdit(bool isOwner, bool? status)
    {
        Authorize(isOwner);
        if (status == true)
            throw new BusinessException("Onaylanmış veya ödenmiş kayıt düzenlenemez.");
    }

    /// <summary>Ekranda görülen kayıt ile veritabanındaki aynı değilse işlemi durdurur.</summary>
    public static void SameVersion(DateTime? current, DateTime? seen)
    {
        if (current != seen)
            throw new ConflictException(Conflict);
    }

    public const string Conflict = "Bu kayıt siz incelerken değiştirildi. Pencereyi kapatıp güncel hâlini açın.";
}
