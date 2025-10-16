using System.Net;
using System.Text.Json;
using MedScheduler.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MedScheduler.Api.Exceptions;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        var correlationId = httpContext.TraceIdentifier;
        
        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["RequestPath"] = httpContext.Request.Path,
            ["RequestMethod"] = httpContext.Request.Method,
            ["UserAgent"] = httpContext.Request.Headers.UserAgent.ToString(),
            ["RemoteIpAddress"] = httpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
        }))
        {
            try
            {
                logger.LogInformation("Starting request {Method} {Path}", 
                    httpContext.Request.Method, httpContext.Request.Path);
                
                await next(httpContext);
                
                logger.LogInformation("Completed request {Method} {Path} with status {StatusCode}", 
                    httpContext.Request.Method, httpContext.Request.Path, httpContext.Response.StatusCode);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An unhandled exception occurred: {Message} | CorrelationId: {CorrelationId}", 
                    ex.Message, correlationId);
                await HandleExceptionAsync(httpContext, ex);
            }
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, details) = GetStatusCodeAndMessage(exception);

        context.Response.StatusCode = statusCode;

        var response = new
        {
            statusCode,
            message,
            details,
            timestamp = DateTime.UtcNow,
            path = context.Request.Path,
            method = context.Request.Method,
            traceId = context.TraceIdentifier
        };

        var result = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(result);
    }

    private static (int statusCode, string message, object? details) GetStatusCodeAndMessage(Exception exception)
    {
        return exception switch
        {
            ValidationException validationEx => ((int)HttpStatusCode.BadRequest, "Erro de validação", validationEx.Errors),
            UserNotFoundException => ((int)HttpStatusCode.NotFound, exception.Message, null),
            DoctorNotFoundException => ((int)HttpStatusCode.NotFound, exception.Message, null),
            ScheduleNotFoundException => ((int)HttpStatusCode.NotFound, exception.Message, null),
            InvalidCredentialsException => ((int)HttpStatusCode.Unauthorized, exception.Message, null),
            ScheduleConflictException => ((int)HttpStatusCode.Conflict, exception.Message, null),
            ScheduleNotAvailableException => ((int)HttpStatusCode.Conflict, exception.Message, null),
            ArgumentException => ((int)HttpStatusCode.BadRequest, exception.Message, null),
            UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, "Acesso não autorizado", null),
            DbUpdateConcurrencyException => ((int)HttpStatusCode.Conflict, "Conflito de concorrência", null),
            DbUpdateException => ((int)HttpStatusCode.BadRequest, "Erro ao salvar dados no banco", null),
            _ => ((int)HttpStatusCode.InternalServerError, "Erro interno do servidor", null)
        };
    }
}