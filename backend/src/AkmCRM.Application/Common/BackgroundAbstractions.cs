namespace AkmCRM.Application.Common;

public interface ILogArchiver
{
    Task<int> ArchiveAsync(DateTime before, CancellationToken cancellationToken);
}

public record EmailMessage(IReadOnlyList<(string Name, string Email)> To, string Subject, string Text);

/// <summary>E-postayı arka planda gönderilmek üzere kuyruğa alır; posta ayarı yoksa yok sayar.</summary>
public interface IEmailQueue
{
    bool IsEnabled { get; }
    void Enqueue(EmailMessage message);
}
