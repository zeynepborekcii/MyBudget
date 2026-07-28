using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyBudget.Application.Exceptions;

namespace MyBudget.Api.Middlewares;

/// <summary>
/// Proje genelindeki tüm unhandled exception'ları yakalayarak RFC 7807 (ProblemDetails)
/// formatında standart ve güvenli bir JSON dönmesini sağlayan merkezi hata yönetimi katmanı.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IDictionary<Type, Func<Exception, HttpContext, Task>> _exceptionHandlers;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;

        // 3. Exception Mapping: Hata tiplerine göre çalışacak metodların merkezi olarak yönetilmesi
        _exceptionHandlers = new Dictionary<Type, Func<Exception, HttpContext, Task>>
        {
            { typeof(ValidationException), HandleValidationExceptionAsync },
            { typeof(BadRequestException), HandleBadRequestExceptionAsync },
            { typeof(NotFoundException), HandleNotFoundExceptionAsync },
            { typeof(UnauthorizedAccessException), HandleUnauthorizedAccessExceptionAsync }
        };
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var exceptionType = exception.GetType();

        if (_exceptionHandlers.TryGetValue(exceptionType, out var handler))
        {
            // 2. Loglama: Beklenen iş kuralları ve doğrulama hataları Warning olarak loglanır
            _logger.LogWarning(exception, "Beklenen bir hata oluştu. TraceId: {TraceId}", context.TraceIdentifier);
            await handler.Invoke(exception, context);
            return;
        }

        // 2. Loglama: Beklenmeyen sistem hataları Error seviyesinde loglanır
        _logger.LogError(exception, "Beklenmeyen bir sistem hatası oluştu. TraceId: {TraceId}", context.TraceIdentifier);
        await HandleUnknownExceptionAsync(exception, context);
    }

    private async Task HandleValidationExceptionAsync(Exception exception, HttpContext context)
    {
        var ex = (ValidationException)exception;
        var problemDetails = CreateProblemDetails(context, HttpStatusCode.BadRequest, "Validation Error", "https://tools.ietf.org/html/rfc7231#section-6.5.1", ex.Message);
        
        // 5. Validation Response: Property bazlı dizi (array) döndüren 'errors' objesi ekleniyor
        problemDetails.Extensions.Add("errors", ex.Errors);
        
        await WriteResponseAsync(context, problemDetails, HttpStatusCode.BadRequest);
    }

    private async Task HandleBadRequestExceptionAsync(Exception exception, HttpContext context)
    {
        var problemDetails = CreateProblemDetails(context, HttpStatusCode.BadRequest, "Bad Request", "https://tools.ietf.org/html/rfc7231#section-6.5.1", exception.Message);
        await WriteResponseAsync(context, problemDetails, HttpStatusCode.BadRequest);
    }

    private async Task HandleNotFoundExceptionAsync(Exception exception, HttpContext context)
    {
        var problemDetails = CreateProblemDetails(context, HttpStatusCode.NotFound, "Not Found", "https://tools.ietf.org/html/rfc7231#section-6.5.4", exception.Message);
        await WriteResponseAsync(context, problemDetails, HttpStatusCode.NotFound);
    }

    private async Task HandleUnauthorizedAccessExceptionAsync(Exception exception, HttpContext context)
    {
        var problemDetails = CreateProblemDetails(context, HttpStatusCode.Unauthorized, "Unauthorized", "https://tools.ietf.org/html/rfc7235#section-3.1", exception.Message);
        await WriteResponseAsync(context, problemDetails, HttpStatusCode.Unauthorized);
    }

    private async Task HandleUnknownExceptionAsync(Exception exception, HttpContext context)
    {
        // 4. Güvenlik: Beklenmeyen hatalarda kullanıcıya ASLA teknik detay, StackTrace vs. sızdırılmaz.
        var problemDetails = CreateProblemDetails(context, HttpStatusCode.InternalServerError, "Internal Server Error", "https://tools.ietf.org/html/rfc7231#section-6.6.1", "Sistemde beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.");
        await WriteResponseAsync(context, problemDetails, HttpStatusCode.InternalServerError);
    }

    private static ProblemDetails CreateProblemDetails(HttpContext context, HttpStatusCode statusCode, string title, string type, string detail)
    {
        // 1. ProblemDetails: RFC 7807 standardına tam uyum
        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Type = type,
            Detail = detail,
            Instance = context.Request.Path
        };

        // İleride eklenecek CorrelationId middleware'i ile entegre traceId ve UTC timestamp
        problemDetails.Extensions.Add("traceId", context.TraceIdentifier);
        problemDetails.Extensions.Add("timestamp", DateTime.UtcNow);

        return problemDetails;
    }

    private static async Task WriteResponseAsync(HttpContext context, ProblemDetails problemDetails, HttpStatusCode statusCode)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;
        var result = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(result);
    }
}
