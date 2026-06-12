using System.Net;
using System.Text.Json;
using UnitConversionAPI.Application.Exceptions;

namespace UnitConversionAPI.API.Middleware;

/// <summary>
/// Global exception-handling middleware.
/// Catches known domain exceptions and maps them to appropriate HTTP status codes,
/// returning a consistent <c>application/problem+json</c> response.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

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
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            UnitNotFoundException e       => (HttpStatusCode.BadRequest,  "Unit Not Found",         e.Message),
            IncompatibleUnitsException e  => (HttpStatusCode.BadRequest,  "Incompatible Units",     e.Message),
            CategoryNotFoundException e   => (HttpStatusCode.NotFound,    "Category Not Found",     e.Message),
            _                             => (HttpStatusCode.InternalServerError, "Internal Server Error", "An unexpected error occurred.")
        };

        var problem = new
        {
            type   = $"https://httpstatuses.io/{(int)statusCode}",
            title,
            status = (int)statusCode,
            detail,
            instance = context.Request.Path.Value,
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode  = (int)statusCode;

        return context.Response.WriteAsync(JsonSerializer.Serialize(problem, SerializerOptions));
    }
}
