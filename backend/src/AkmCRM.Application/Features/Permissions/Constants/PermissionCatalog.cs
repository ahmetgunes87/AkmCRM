using AkmCRM.Application.Features.Advances;
using AkmCRM.Application.Features.Announcements;
using AkmCRM.Application.Features.AuditLogs;
using AkmCRM.Application.Features.CollectionDatas;
using AkmCRM.Application.Features.Dashboard;
using AkmCRM.Application.Features.Demands;
using AkmCRM.Application.Features.EmployeesOfTheMonth;
using AkmCRM.Application.Features.Products;
using AkmCRM.Application.Features.ScanDatas;
using AkmCRM.Application.Features.Tickets;
using AkmCRM.Application.Features.Users;

namespace AkmCRM.Application.Features.Permissions;

public record PermissionModule(string Key, string Label, string Group, string[] Actions);

/// <summary>
/// Yetkilendirilebilen modüller. Yeni modül sona eklenir; OperationClaim kimlikleri sıraya göre üretildiğinden
/// mevcut satırların yeri değiştirilmemelidir. Ekledikten sonra EF migration oluşturulur.
/// </summary>
public static class PermissionCatalog
{
    private const string R = "Read", C = "Create", U = "Update", D = "Delete";

    public static readonly IReadOnlyList<PermissionModule> Modules =
    [
        new(DashboardTotalsOperationClaims.Section, "Kontrol paneli toplamları", "Genel", [R]),
        new(TicketsOperationClaims.Section, "Destek", "Genel", [R, C, U, D]),
        new(AllTicketsOperationClaims.Section, "Tüm personel destekleri", "Genel", [R, U, D]),
        new(MyPermitsOperationClaims.Section, "İzinlerim", "Benim", [R, C, D]),
        new(MyCostsOperationClaims.Section, "Masraflarım", "Benim", [R, C, D]),
        new(MyAdvancesOperationClaims.Section, "Avanslarım", "Benim", [R, C, D]),
        new(MyDemandsOperationClaims.Section, "Taleplerim", "Benim", [R, C, D]),
        new(PersonnelPermitsOperationClaims.Section, "Personel izinleri", "Personel", [R, U, D]),
        new(PermitTableOperationClaims.Section, "Personel izin tablosu", "Personel", [R]),
        new(PersonnelCostsOperationClaims.Section, "Personel masrafları", "Personel", [R, U, D]),
        new(PersonnelAdvancesOperationClaims.Section, "Personel avansları", "Personel", [R, U, D]),
        new(PersonnelDemandsOperationClaims.Section, "Personel talepleri", "Personel", [R, U, D]),
        new(ScanDatasOperationClaims.Section, "Tarama verileri (kendi kayıtları)", "Operasyon", [R, C, U, D]),
        new(AllScanDatasOperationClaims.Section, "Tarama verileri (tüm kayıtlar)", "Operasyon", [R, U, D]),
        new(UsersOperationClaims.Section, "Kullanıcılar", "Yönetim", [R, C, U]),
        new(UserDetailsOperationClaims.Section, "Kullanıcı kişisel bilgileri", "Yönetim", [R, U]),
        new(ProductsOperationClaims.Section, "Ürünler", "Yönetim", [R, C, U]),
        new(AnnouncementsOperationClaims.Section, "Duyurular", "Yönetim", [R, C, U, D]),
        new(EmployeesOfTheMonthOperationClaims.Section, "Ayın elemanları", "Yönetim", [R, C, D]),
        new(CollectionDatasOperationClaims.Section, "Tahsilat verileri", "Yönetim", [R, C, D]),
        new(AuditLogsOperationClaims.Section, "Loglar", "Yönetim", [R]),
    ];

    public static readonly IReadOnlyList<string> Claims =
        Modules.SelectMany(m => m.Actions.Select(a => $"{m.Key}.{a}")).ToList();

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

    private static IEnumerable<string> All(string key) => Claims.Where(x => x.StartsWith(key + "."));
}
