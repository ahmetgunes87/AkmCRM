using System.Threading.Channels;
using AkmCRM.Application.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MimeKit;
using NArchitecture.Core.Mailing;
using NArchitecture.Core.Mailing.MailKit;

namespace AkmCRM.Infrastructure;

/// <summary>nArchitecture MailKit servisiyle arka planda gönderir; posta hatası kullanıcı işlemini etkilemez.</summary>
public class EmailQueue : BackgroundService, IEmailQueue
{
    private readonly Channel<EmailMessage> _channel = Channel.CreateBounded<EmailMessage>(new BoundedChannelOptions(1000) { FullMode = BoundedChannelFullMode.DropOldest });
    private readonly ILogger<EmailQueue> _logger;
    private readonly MailSettings? _settings;
    private readonly string _url;

    public EmailQueue(IConfiguration configuration, ILogger<EmailQueue> logger)
    {
        _logger = logger;
        _settings = configuration.GetSection("MailSettings").Get<MailSettings>();
        _url = (configuration["App:Url"] ?? "").TrimEnd('/');
        IsEnabled = !string.IsNullOrWhiteSpace(_settings?.Server) && !string.IsNullOrWhiteSpace(_settings.SenderEmail);
    }

    public bool IsEnabled { get; }

    public void Enqueue(EmailMessage message)
    {
        if (IsEnabled)
            _channel.Writer.TryWrite(message);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!IsEnabled)
            return;
        MailKitMailService service = new(_settings!);
        await foreach (EmailMessage message in _channel.Reader.ReadAllAsync(stoppingToken))
            try
            {
                string text = message.Text.Replace("{url}", _url);
                string html = $"<p>{System.Net.WebUtility.HtmlEncode(text).Replace("\n", "<br>")}</p>";
                // Bağlantı kurma eşzamanlı olduğundan ayrı iş parçacığında yürütülür.
                await Task.Run(() => service.SendEmailAsync(new Mail(message.Subject, text, html, [.. message.To.Select(x => new MailboxAddress(x.Name, x.Email))])), stoppingToken)
                    .WaitAsync(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException || !stoppingToken.IsCancellationRequested)
            {
                _logger.LogWarning(exception, "E-posta gönderilemedi: {Subject}", message.Subject);
            }
    }
}
