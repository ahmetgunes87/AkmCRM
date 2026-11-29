using AkmCRM.Application.Common;
using AkmCRM.Persistence.Contexts;
using AkmCRM.Persistence.Maintenance;
using AkmCRM.Persistence.Repositories;
using AkmCRM.Persistence.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        FieldEncryption.Configure(configuration["Encryption:Key"]);
        services.AddScoped<ILogArchiver, LogArchiver>();
        string connectionString =
            configuration.GetConnectionString("AkmCRM")
            ?? throw new InvalidOperationException("ConnectionStrings:AkmCRM tanımlı değil.");
        services.AddDbContext<AkmCrmDbContext>(options => options.UseSqlServer(connectionString));

        // IXRepository -> XRepository
        foreach (Type type in typeof(AdvanceRepository).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && t.Name.EndsWith("Repository")))
        {
            Type? contract = type.GetInterface("I" + type.Name);
            if (contract is not null)
                services.AddScoped(contract, type);
        }
        return services;
    }
}
