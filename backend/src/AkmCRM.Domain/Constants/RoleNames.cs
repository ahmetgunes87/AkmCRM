namespace AkmCRM.Domain.Constants;

public static class RoleNames
{
    /// <summary>Tüm yetkilere sahip, değiştirilemez rol. nArchitecture GeneralOperationClaims.Admin ile aynıdır.</summary>
    public const string Admin = NArchitecture.Core.Security.Constants.GeneralOperationClaims.Admin;
    public const string Manager = "Yönetici";
    public const string Scanner = "Tarama Elemani";
    public const string Hr = "Insan Kaynaklari";
    public const string Engineer = "Mühendis";
    public const string Accounting = "Muhasebe";
    public const string Planner = "Planlama Uzmani";
}
