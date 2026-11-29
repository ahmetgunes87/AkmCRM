using AkmCRM.Application.Common;
using AkmCRM.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AkmCRM.Infrastructure;

/// <summary>Eski kullanıcı hareketlerini günde bir kez LogArchives tablosuna taşır. LogArchive:KeepDays 0 ise kapalıdır.</summary>
public class LogArchiveWorker(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<LogArchiveWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int days = configuration.GetValue("LogArchive:KeepDays", 365);
        if (days <= 0)
            return;
        using PeriodicTimer timer = new(TimeSpan.FromDays(1));
        do
        {
            try
            {
                using IServiceScope scope = scopes.CreateScope();
                int moved = await scope.ServiceProvider.GetRequiredService<ILogArchiver>().ArchiveAsync(Clock.Today.AddDays(-days), stoppingToken);
                if (moved > 0)
                    logger.LogInformation("{Count} log kaydı arşivlendi.", moved);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Log arşivleme başarısız.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
