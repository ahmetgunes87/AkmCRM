using System.Globalization;
using System.Reflection;
using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Permissions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NArchitecture.Core.Application.Pipelines;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.Mediator.DependencyInjection;
using NArchitecture.Core.Security.OtpAuthenticator;
using NArchitecture.Core.Security.OtpAuthenticator.OtpNet;

namespace AkmCRM.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        services.AddMediator(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddNArchitecturePipelines();
        });

        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");
        ValidatorOptions.Global.DisplayNameResolver = (_, member, _) =>
            member is null ? null : Common.DisplayNames.Find(member.Name);
        services.AddValidatorsFromAssembly(assembly);

        foreach (Type rules in assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(BaseBusinessRules)) && !t.IsAbstract))
            services.AddScoped(rules);

        services.AddMemoryCache();
        services.AddScoped<PermissionService>();
        services.AddScoped<AuthTokenService>();
        services.AddScoped<LoginLockout>();
        services.AddSingleton<SessionRevocations>();
        services.AddScoped<RequestNotifier>();
        services.AddScoped<AuditLabels>();
        services.AddScoped<NotificationService>();
        services.AddScoped<ReminderService>();
        services.AddScoped<IOtpAuthenticatorHelper, OtpNetOtpAuthenticatorHelper>();
        services.AddScoped<OtpService>();
        services.AddScoped<PasswordResetService>();
        return services;
    }
}
