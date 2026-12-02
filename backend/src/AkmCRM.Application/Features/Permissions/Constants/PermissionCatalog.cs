using AkmCRM.Application.Features.Advances;
using AkmCRM.Application.Features.Announcements;
using AkmCRM.Application.Features.AuditLogs;
using AkmCRM.Application.Features.CollectionDatas;
using AkmCRM.Application.Features.Dashboard;
using AkmCRM.Application.Features.Demands;
using AkmCRM.Application.Features.EmployeesOfTheMonth;
using AkmCRM.Application.Features.Municipalities;
using AkmCRM.Application.Features.PersonnelFiles;
using AkmCRM.Application.Features.Products;
using AkmCRM.Application.Features.ScanDatas;
using AkmCRM.Application.Features.Tickets;
using AkmCRM.Application.Features.Users;

namespace AkmCRM.Application.Features.Permissions;

public record PermissionModule(string Key, string Label, string Group, string[] Actions);

/// <summary>
/// Yetkilendirilebilen modüller. OperationClaim kimlikleri <see cref="Claims"/> sırasından üretilir: mevcut sıra bozulmamalı,
/// sonradan eklenen her yetki <see cref="AddedClaims"/> sonuna yazılmalıdır. Ardından EF migration oluşturulur.
/// </summary>
public static class PermissionCatalog
{
    private const string R = "Read", C = "Create", U = "Update", D = "Delete";

    public static readonly IReadOnlyList<PermissionModule> Modules =
    [
        new(DashboardTotalsOperationClaims.Section, "Kontrol paneli toplamları", "Genel", [R]),
        new(TicketsOperationClaims.Section, "Destek", "Genel", [R, C, U, D]),
        new(AllTicketsOperationClaims.Section, "Tüm personel destekleri", "Genel", [R, U, D]),
        new(MyPermitsOperationClaims.Section, "İzinlerim", "Benim", [R, C, U, D]),
        new(MyCostsOperationClaims.Section, "Masraflarım", "Benim", [R, C, U, D]),
        new(MyAdvancesOperationClaims.Section, "Avanslarım", "Benim", [R, C, U, D]),
        new(MyDemandsOperationClaims.Section, "Taleplerim", "Benim", [R, C, U, D]),
        new(PersonnelPermitsOperationClaims.Section, "Personel izinleri", "Personel", [R, U, D]),
        new(PermitTableOperationClaims.Section, "Personel izin tablosu", "Personel", [R]),
        new(PersonnelCostsOperationClaims.Section, "Personel masrafları", "Personel", [R, U, D]),
        new(PersonnelAdvancesOperationClaims.Section, "Personel avansları", "Personel", [R, U, D]),
        new(PersonnelDemandsOperationClaims.Section, "Personel talepleri", "Personel", [R, U, D]),
        new(PersonnelFilesOperationClaims.Section, "Personel özlük dosyaları", "Personel", [R, C, U, D]),
        new(ScanDatasOperationClaims.Section, "Tarama verileri (kendi kayıtları)", "Operasyon", [R, C, U, D]),
        new(AllScanDatasOperationClaims.Section, "Tarama verileri (tüm kayıtlar)", "Operasyon", [R, U, D]),
        new(UsersOperationClaims.Section, "Kullanıcılar", "Yönetim", [R, C, U, D]),
        new(UserDetailsOperationClaims.Section, "Kullanıcı kişisel bilgileri", "Yönetim", [R, U]),
        new(ProductsOperationClaims.Section, "Ürünler", "Yönetim", [R, C, U, D]),
        new(MunicipalitiesOperationClaims.Section, "Belediyeler", "Yönetim", [R, C, U, D]),
        new(AnnouncementsOperationClaims.Section, "Duyurular", "Yönetim", [R, C, U, D]),
        new(EmployeesOfTheMonthOperationClaims.Section, "Ayın elemanları", "Yönetim", [R, C, U, D]),
        new(CollectionDatasOperationClaims.Section, "Tahsilat verileri", "Yönetim", [R, C, U, D]),
        new(AuditLogsOperationClaims.Section, "Loglar", "Yönetim", [R, D]),
    ];

    /// <summary>İlk sürümden sonra eklenen yetkiler (ekleme sırasıyla). Varsayılan şablonlara migration içinde eklenir.</summary>
    public static readonly IReadOnlyList<string> AddedClaims =
    [
        EmployeesOfTheMonthOperationClaims.Update,
        CollectionDatasOperationClaims.Update,
        ProductsOperationClaims.Delete,
        UsersOperationClaims.Delete,
        AuditLogsOperationClaims.Delete,
        MyPermitsOperationClaims.Update,
        MyCostsOperationClaims.Update,
        MyAdvancesOperationClaims.Update,
        MyDemandsOperationClaims.Update,
        MunicipalitiesOperationClaims.Read,
        MunicipalitiesOperationClaims.Create,
        MunicipalitiesOperationClaims.Update,
        MunicipalitiesOperationClaims.Delete,
        PersonnelFilesOperationClaims.Read,
        PersonnelFilesOperationClaims.Create,
        PersonnelFilesOperationClaims.Update,
        PersonnelFilesOperationClaims.Delete,
    ];

    public static readonly IReadOnlyList<string> Claims =
    [
        .. Modules.SelectMany(m => m.Actions.Select(a => $"{m.Key}.{a}")).Except(AddedClaims),
        .. AddedClaims,
    ];

    public static readonly IReadOnlyList<string> RoleSeed =
        [RoleNames.Admin, RoleNames.Manager, RoleNames.Scanner, RoleNames.Hr, RoleNames.Engineer, RoleNames.Accounting, RoleNames.Planner];

    /// <summary>İlk kurulumdaki rol şablonları; sonrasında Admin ekrandan değiştirir. Admin rolünün şablona ihtiyacı yoktur.</summary>
    public static IEnumerable<string> DefaultClaims(string role)
    {
        string[] own =
        [
            .. All(MyPermitsOperationClaims.Section), .. All(MyCostsOperationClaims.Section), .. All(MyAdvancesOperationClaims.Section),
            .. All(MyDemandsOperationClaims.Section), .. All(TicketsOperationClaims.Section),
        ];
        string[] hr =
        [
            .. All(UsersOperationClaims.Section), .. All(UserDetailsOperationClaims.Section), .. All(ProductsOperationClaims.Section),
            .. All(AnnouncementsOperationClaims.Section), .. All(EmployeesOfTheMonthOperationClaims.Section), .. All(CollectionDatasOperationClaims.Section),
            PersonnelDemandsOperationClaims.Read, PersonnelDemandsOperationClaims.Update,
            PersonnelPermitsOperationClaims.Read, PersonnelPermitsOperationClaims.Update, PermitTableOperationClaims.Read,
        ];
        string[] finance =
        [
            PersonnelCostsOperationClaims.Read, PersonnelCostsOperationClaims.Update,
            PersonnelAdvancesOperationClaims.Read, PersonnelAdvancesOperationClaims.Update, PersonnelPermitsOperationClaims.Read,
        ];
        string[] scan = [ScanDatasOperationClaims.Read, ScanDatasOperationClaims.Create, ScanDatasOperationClaims.Update];
        string[] scanAll = [.. scan, AllScanDatasOperationClaims.Read, AllScanDatasOperationClaims.Update];

        return (
            role switch
            {
                RoleNames.Manager =>
                [
                    .. own, .. hr, .. finance, .. scanAll, DashboardTotalsOperationClaims.Read,
                    ScanDatasOperationClaims.Delete, AllScanDatasOperationClaims.Delete,
                ],
                RoleNames.Hr => [.. own, .. hr],
                RoleNames.Accounting => [.. own, .. finance],
                RoleNames.Planner => [.. own, .. scanAll, PersonnelPermitsOperationClaims.Read],
                RoleNames.Engineer or RoleNames.Scanner => [.. own, .. scan],
                _ => Array.Empty<string>(),
            }
        ).Distinct();
    }

    /// <summary>İlk kurulumdaki rol açıklamaları; sonrasında Admin ekrandan değiştirir.</summary>
    public static string DefaultDescription(string role) =>
        role switch
        {
            RoleNames.Admin => "Tüm modüllerde tam yetkilidir. Rolleri ve kullanıcı yetkilerini yalnızca Admin düzenler.",
            RoleNames.Manager =>
                "Personelin izin, masraf, avans ve taleplerini görüp karara bağlar. Tüm tarama verilerini, kullanıcıları, ürünleri, belediyeleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir; panel toplamlarını görür. Kendi taleplerini ve destek kayıtlarını oluşturur.",
            RoleNames.Hr =>
                "Kullanıcıları ve kişisel bilgilerini, ürünleri, duyuruları, ayın elemanlarını ve tahsilat verilerini yönetir. Personelin izin ve taleplerini karara bağlar, izin tablosunu görür. Kendi taleplerini ve destek kayıtlarını oluşturur.",
            RoleNames.Accounting => "Personelin masraf ve avanslarını görüp karara bağlar, izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.",
            RoleNames.Planner => "Tüm tarama verilerini görüp düzenler, yeni kayıt ekler. Personel izinlerini görüntüler. Kendi taleplerini ve destek kayıtlarını oluşturur.",
            RoleNames.Engineer or RoleNames.Scanner => "Tarama verisi ekler, yalnızca kendi kayıtlarını görüp düzenler. Kendi izin, masraf, avans ve ürün taleplerini, destek kayıtlarını oluşturur.",
            _ => string.Empty,
        };

    private static IEnumerable<string> All(string key) => Claims.Except(AddedClaims).Where(x => x.StartsWith(key + "."));
}
