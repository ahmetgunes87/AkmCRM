using System.Net.Mime;
using AkmCRM.Application.Common;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.CrossCuttingConcerns.Exception.WebApi.Handlers;
using NArchitecture.Core.CrossCuttingConcerns.Exception.WebApi.HttpProblemDetails;
using NArchitecture.Core.CrossCuttingConcerns.Exception.WebApi.Middleware;
using ILogger = NArchitecture.Core.CrossCuttingConcerns.Logging.Abstraction.ILogger;

namespace AkmCRM.WebApi.Middleware;

/// <summary>
/// nArchitecture middleware'i; oturumu açık kullanıcının yetkisizliğini 401 yerine 403 döndürür ve mesajları Türkçeleştirir.
/// </summary>
public class AkmExceptionMiddleware(RequestDelegate next, IHttpContextAccessor accessor, ILogger logger)
    : ExceptionMiddleware(next, accessor, logger)
{
    private readonly IHttpContextAccessor _accessor = accessor;

    protected override Task HandleExceptionAsync(HttpResponse response, dynamic exception)
    {
        if (response.HasStarted)
            return Task.CompletedTask;
        if (exception is OperationCanceledException)
        {
            response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return Task.CompletedTask;
        }
        if (exception is DbUpdateConcurrencyException)
            exception = new ConflictException(Guard.Conflict);
        if (exception is AuthorizationException authorization && _accessor.HttpContext?.User.Identity?.IsAuthenticated == true)
        {
            string message = authorization.Message == "You are not authorized." ? "Bu işlem için yetkiniz yok." : authorization.Message;
            response.StatusCode = StatusCodes.Status403Forbidden;
            response.ContentType = MediaTypeNames.Application.ProblemJson;
            return response.WriteAsJsonAsync(new AuthorizationProblemDetails(message) { Status = StatusCodes.Status403Forbidden });
        }
        // Temel sınıf tek bir HttpExceptionHandler örneğini tüm isteklerde paylaşır; eşzamanlı hatalarda yanıtlar
        // birbirine karışır. Bu yüzden her istek için ayrı örnek kullanılır.
        response.ContentType = MediaTypeNames.Application.ProblemJson;
        return (Task)new HttpExceptionHandler { Response = response }.HandleException(exception);
    }

    protected override Task LogException(HttpContext context, Exception exception)
    {
        // İş kuralı ve doğrulama hataları beklenen durumlardır, hata günlüğünü doldurmasın.
        if (exception is BusinessException or ValidationException or AuthorizationException or NotFoundException or ConflictException or DbUpdateConcurrencyException or OperationCanceledException)
            return Task.CompletedTask;
        return base.LogException(context, exception);
    }
}
