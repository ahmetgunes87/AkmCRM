using AkmCRM.Application.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AkmCRM.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration, string contentRoot)
    {
        string root = configuration["FileStorage:Root"] ?? throw new InvalidOperationException("FileStorage:Root tanımlı değil.");
        services.AddSingleton<IFileStorage>(new LocalFileStorage(Path.GetFullPath(root, contentRoot)));
        services.AddSingleton<IExcelExporter, ClosedXmlExporter>();
        services.AddSingleton<EmailQueue>();
        services.AddSingleton<IEmailQueue>(x => x.GetRequiredService<EmailQueue>());
        services.AddHostedService(x => x.GetRequiredService<EmailQueue>());
        services.AddHostedService<LogArchiveWorker>();
        services.AddHostedService<ReminderWorker>();
        return services;
    }
}
