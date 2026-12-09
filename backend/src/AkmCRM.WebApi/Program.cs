using System.Globalization;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using AkmCRM.Application;
using AkmCRM.Application.Common;
using AkmCRM.Application.Features.Auth;
using AkmCRM.Infrastructure;
using AkmCRM.Persistence;
using AkmCRM.Persistence.Contexts;
using AkmCRM.Persistence.Security;
using AkmCRM.WebApi;
using AkmCRM.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NArchitecture.Core.CrossCuttingConcerns.Logging.Configurations;
using NArchitecture.Core.CrossCuttingConcerns.Logging.Serilog.File;
using NArchitecture.Core.Security.Encryption;
using NArchitecture.Core.Security.JWT;
using NArchitecture.Core.Security.WebApi.Swagger.Extensions;
using ILogger = NArchitecture.Core.CrossCuttingConcerns.Logging.Abstraction.ILogger;

// Form ve sorgu alanları (ör. "99.90") sunucunun diline göre değişmeden okunsun; tr-TR altında 9990 olurdu.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IConfiguration configuration = builder.Configuration;

TokenOptions tokenOptions =
    configuration.GetSection("TokenOptions").Get<TokenOptions>()
    ?? throw new InvalidOperationException("TokenOptions tanımlı değil.");
// İmza anahtarı geliştirmede user-secrets'ta, canlıda ortam değişkenindedir; yoksa uygulama açılmaz.
if (string.IsNullOrWhiteSpace(tokenOptions.SecurityKey) || tokenOptions.SecurityKey.Length < 64)
    throw new InvalidOperationException(
        "TokenOptions:SecurityKey tanımlı değil ya da 64 karakterden kısa (geliştirme: dotnet user-secrets set TokenOptions:SecurityKey <anahtar>, canlı: TokenOptions__SecurityKey ortam değişkeni).");

builder.Services.AddHttpContextAccessor();
builder.Services.AddApplicationServices();
builder.Services.AddPersistenceServices(configuration);
builder.Services.AddInfrastructureServices(configuration, builder.Environment.ContentRootPath);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IAuditLogger, AuditLogger>();
builder.Services.AddScoped(_ => new AkmJwtHelper(tokenOptions));
builder.Services.AddSingleton<ILogger>(
    new SerilogFileLogger(configuration.GetSection("FileLogConfiguration").Get<FileLogConfiguration>() ?? new FileLogConfiguration("/logs/"))
);

builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = tokenOptions.Issuer,
            ValidAudience = tokenOptions.Audience,
            IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey),
            ClockSkew = TimeSpan.FromSeconds(30),
        }
    );
builder.Services.AddScoped<IClaimsTransformation, PermissionClaimsTransformation>();
builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "?",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = configuration.GetValue("LoginAttemptsPerMinute", 10), Window = TimeSpan.FromMinutes(1) }));
});

string[] origins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

// Ters vekil arkasında gerçek istemci IP'si; yalnızca varsayılan (loopback) vekile güvenilir.
builder.Services.Configure<ForwardedHeadersOptions>(x => x.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "AKM CRM API", Version = "v1" });
    options.CustomSchemaIds(x => x.FullName!.Replace('+', '.'));
    options.AddSecurityDefinition(
        BearerSecurityRequirementOperationFilter.SecuritySchemeName,
        new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" }
    );
    options.OperationFilter<BearerSecurityRequirementOperationFilter>();
});

WebApplication app = builder.Build();

// Tek seferlik bakım: dotnet run -- encrypt-data
if (args.Contains("encrypt-data"))
{
    using IServiceScope scope = app.Services.CreateScope();
    int count = await DataEncryptor.RunAsync(scope.ServiceProvider.GetRequiredService<AkmCrmDbContext>());
    Console.WriteLine($"{count} kullanıcının hassas alanları şifrelendi.");
    return;
}

app.UseForwardedHeaders();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// React derlemesi wwwroot'a kopyalanırsa aynı siteden sunulur.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
// Pasife alınan hesabın jetonu geçerli olsa da oturumu kapanır (PermissionClaimsTransformation kimliği boşaltır).
app.Use((context, next) =>
{
    bool rejected =
        context.Request.Headers.Authorization.Count > 0
        && context.User.Identity?.IsAuthenticated != true
        && !context.Request.Path.StartsWithSegments("/api/auth");
    if (!rejected)
        return next(context);
    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    return Task.CompletedTask;
});
// Parolası Admin tarafından belirlenen kullanıcı, kendi parolasını belirleyene kadar yalnızca parola değiştirme ve oturum işlemlerini yapabilir.
app.Use(async (context, next) =>
{
    PathString path = context.Request.Path;
    bool blocked =
        context.User.HasClaim(x => x.Type == PermissionClaimsTransformation.PasswordChangeRequired)
        && path.StartsWithSegments("/api")
        && !path.StartsWithSegments("/api/auth")
        && !path.StartsWithSegments("/api/account/me")
        && !path.StartsWithSegments("/api/account/password");
    if (!blocked)
    {
        await next(context);
        return;
    }
    context.Response.StatusCode = StatusCodes.Status403Forbidden;
    await context.Response.WriteAsJsonAsync(new { status = 403, detail = "Devam etmek için önce kendi parolanızı belirleyin." });
});
app.UseMiddleware<AkmExceptionMiddleware>();
app.UseAuthorization();

app.MapControllers();
app.Map("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
