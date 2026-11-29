namespace AkmCRM.Application.Common;

/// <summary>Doğrulama mesajlarında kullanılan Türkçe alan adları.</summary>
public static class DisplayNames
{
    private static readonly Dictionary<string, string> Names = new()
    {
        ["Amount"] = "Tutar", ["Explanation"] = "Açıklama", ["Title"] = "Başlık", ["Date"] = "Tarih",
        ["Year"] = "Yıl", ["Month"] = "Ay",
                ["UserId"] = "Kullanıcı", ["CityId"] = "İl", ["TownId"] = "İlçe", ["DistrictId"] = "Mahalle",
        ["DataType"] = "Veri Tipi", ["Image"] = "Görsel",
        ["CostType"] = "Masraf Tipi", ["InvoiceNumber"] = "Fatura / Fiş No", ["InvoiceDate"] = "Fatura / Fiş Tarihi",
        ["Vat"] = "Kdv Oranı", ["ProductId"] = "Ürün", ["PermitType"] = "İzin Tipi",
        ["StartDate"] = "Başlangıç Tarihi", ["EndDate"] = "Bitiş Tarihi", ["ProductName"] = "Ürün Adı",
        ["Order"] = "Sıra", ["Stock"] = "Stok Miktarı", ["Street"] = "Cadde/Sokak",
        ["BuildingNumber"] = "Bina Numarası", ["BuildingName"] = "Bina Adı", ["ElevatorCount"] = "Asansör Sayısı",
        ["MaintenanceFirm"] = "Bakım Firması", ["ManagerFullName"] = "Bina Yöneticisi", ["Message"] = "Mesaj",
        ["Subject"] = "Konu", ["Priority"] = "Öncelik Seviyesi", ["IdentityNumber"] = "TC Kimlik No",
        ["School"] = "Son Mezun Olunan Okul", ["Job"] = "Meslek", ["Position"] = "Pozisyon",
        ["Experience"] = "Tecrübe", ["Phone"] = "Telefon", ["Iban"] = "Iban", ["Salary"] = "Maaş",
        ["DateOfBirth"] = "Doğum Tarihi", ["StartDateOfWork"] = "İşe Giriş Tarihi", ["Email"] = "Email",
        ["Password"] = "Parola", ["CurrentPassword"] = "Mevcut Parola", ["NewPassword"] = "Yeni Parola",
        ["FullName"] = "Ad Soyad", ["RoleIds"] = "Roller",
    };

    public static string? Find(string member) => Names.GetValueOrDefault(member);
}
