namespace AkmCRM.Application.Common;

public interface ILogArchiver
{
    Task<int> ArchiveAsync(DateTime before, CancellationToken cancellationToken);
}

/// <param name="Path">Uygulama içi bağlantı; adresin kökü App:Url ayarından gelir.</param>
public record EmailMessage(
    IReadOnlyList<(string Name, string Email)> To,
    string Subject,
    string Text,
    string? Path = null,
    string? LinkLabel = null,
    string? Footer = null
);

/// <summary>E-postayı arka planda gönderilmek üzere kuyruğa alır; posta ayarı yoksa yok sayar.</summary>
public interface IEmailQueue
{
    bool IsEnabled { get; }
    void Enqueue(EmailMessage message);
}
