using AkmCRM.Application.Features.Notifications;
using AkmCRM.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AkmCRM.Infrastructure;

/// <summary>
/// Günlük hatırlatmaları her gün Türkiye saatiyle Reminders:Time'dan (varsayılan 08:30) sonra bir kez çalıştırır.
/// Uygulama o saatten sonra başlarsa hemen çalışır. Reminders:Enabled false ise kapalıdır.
/// </summary>
public class ReminderWorker(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<ReminderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue("Reminders:Enabled", true))
            return;
        TimeSpan at = configuration.GetValue("Reminders:Time", new TimeSpan(8, 30, 0));
        DateTime? lastRun = null;
        using PeriodicTimer timer = new(TimeSpan.FromMinutes(10));
        do
        {
            DateTime now = Clock.Now;
            if (lastRun == now.Date || now.TimeOfDay < at)
                continue;
            try
            {
                using IServiceScope scope = scopes.CreateScope();
                int count = await scope.ServiceProvider.GetRequiredService<ReminderService>().RunAsync(now, stoppingToken);
                lastRun = now.Date;
                if (count > 0)
                    logger.LogInformation("{Count} hatırlatma bildirimi oluşturuldu.", count);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Hatırlatmalar oluşturulamadı.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
