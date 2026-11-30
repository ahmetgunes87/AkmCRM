using System.Globalization;

namespace AkmCRM.Application.Features.AuditLogs;

/// <summary>Log metninde kaydı tanıtan kısa ifade: numara ve parantez içinde kime / neye ait olduğu.</summary>
public class AuditLabels(IUserRepository users, IProductRepository products)
{
    private static readonly CultureInfo Turkish = new("tr-TR");

    public async Task<string> ForAsync(Advance x, CancellationToken cancellationToken) =>
        Format(x.Id, await FullNameAsync(x.RequestUserId, cancellationToken), Money(x.Amount));

    public async Task<string> ForAsync(Cost x, CancellationToken cancellationToken) =>
        Format(x.Id, await FullNameAsync(x.RequestUserId, cancellationToken), Money(x.Amount));

    public async Task<string> ForAsync(Demand x, CancellationToken cancellationToken) =>
        Format(x.Id, await FullNameAsync(x.RequestUserId, cancellationToken), await ProductNameAsync(x.ProductId, cancellationToken));

    public async Task<string> ForAsync(Permit x, CancellationToken cancellationToken) =>
        Format(x.Id, await FullNameAsync(x.RequestUserId, cancellationToken));

    public static string For(ScanData x) => Format(x.Id, x.BuildingName);

    public static string Format(long id, params string?[] details)
    {
        string text = string.Join(", ", details.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()));
        return text.Length == 0 ? $"#{id}" : $"#{id} ({text})";
    }

    public static string Money(decimal amount) => amount.ToString("N2", Turkish) + " TL";

    private Task<string?> FullNameAsync(int userId, CancellationToken cancellationToken) =>
        users.Query().Where(x => x.Id == userId).Select(x => (string?)x.FullName).FirstOrDefaultAsync(cancellationToken);

    private Task<string?> ProductNameAsync(int productId, CancellationToken cancellationToken) =>
        products.Query().Where(x => x.Id == productId).Select(x => (string?)x.ProductName).FirstOrDefaultAsync(cancellationToken);
}
