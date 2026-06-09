using System.Net;
using System.Text.Json;
using FinCore.Application.Exceptions;

namespace FinCore.WebAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = MapException(exception);

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(
                exception,
                "Error no controlado en {Method} {Path}",
                context.Request.Method,
                context.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Error de negocio en {Method} {Path}: {Message}",
                context.Request.Method,
                context.Request.Path,
                exception.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new
        {
            message,
            errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }

    private static (HttpStatusCode StatusCode, string Message, object? Errors) MapException(Exception exception)
    {
        return exception switch
        {
            ValidationException validation => (
                HttpStatusCode.BadRequest,
                validation.Message,
                validation.Errors),
            NotFoundException notFound => (
                HttpStatusCode.NotFound,
                notFound.Message,
                null),
            BusinessRuleException business => (
                HttpStatusCode.BadRequest,
                business.Message,
                null),
            UnauthorizedException unauthorized => (
                HttpStatusCode.Unauthorized,
                unauthorized.Message,
                null),
            _ => (
                HttpStatusCode.InternalServerError,
                "Ocurrió un error inesperado. Intente nuevamente más tarde.",
                null)
        };
    }
}
