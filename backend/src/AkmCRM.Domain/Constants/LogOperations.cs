namespace AkmCRM.Domain.Constants;

/// <summary>Logs.Operation kolonunun değerleri.</summary>
public static class LogOperations
{
    public const string Create = "Ekleme";
    public const string Update = "Düzenleme";
    public const string Delete = "Silme";
    public const string Login = "Giriş";
    public const string Logout = "Çıkış";
    public const string FailedLogin = "Başarısız Giriş";

    public static readonly IReadOnlyList<string> All = [Create, Update, Delete, Login, Logout, FailedLogin];
}

/// <summary>Logs.Module kolonunun değerleri.</summary>
public static class LogModules
{
    public const string Session = "Oturum";
    public const string Account = "Hesabım";
    public const string Tickets = "Destek";
    public const string Permits = "İzinler";
    public const string Costs = "Masraflar";
    public const string Advances = "Avanslar";
    public const string Demands = "Talepler";
    public const string ScanDatas = "Tarama Verileri";
    public const string Users = "Kullanıcılar";
    public const string Permissions = "Roller ve Yetkiler";
    public const string Products = "Ürünler";
    public const string Municipalities = "Belediyeler";
    public const string Announcements = "Duyurular";
    public const string EmployeesOfTheMonth = "Ayın Elemanları";
    public const string CollectionDatas = "Tahsilat Verileri";
    public const string PersonnelFiles = "Özlük Dosyaları";
    public const string Polls = "Anketler";

    public static readonly IReadOnlyList<string> All =
    [
        Session, Account, Tickets, Permits, Costs, Advances, Demands, ScanDatas, Users, Permissions, Products, Municipalities, Announcements,
        EmployeesOfTheMonth, CollectionDatas, PersonnelFiles, Polls,
    ];
}
