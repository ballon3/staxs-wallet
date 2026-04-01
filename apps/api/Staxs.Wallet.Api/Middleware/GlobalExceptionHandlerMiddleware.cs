using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using FluentValidation;
using Staxs.Wallet.Application.DTOs.Common;

namespace Staxs.Wallet.Api.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ValidationException validationEx => ErrorResponse.BadRequest(
                "One or more validation errors occurred",
                validationEx.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

            UnauthorizedAccessException unauthorizedEx => ErrorResponse.Unauthorized(unauthorizedEx.Message),
            
            InvalidOperationException invalidOpEx when invalidOpEx.Message.Contains("not found") => 
                ErrorResponse.NotFound(invalidOpEx.Message),
                
            InvalidOperationException invalidOpEx when invalidOpEx.Message.Contains("don't have enough") || 
                                                      invalidOpEx.Message.Contains("Insufficient") ||
                                                      invalidOpEx.Message.Contains("not have a") ||
                                                      invalidOpEx.Message.Contains("Cannot send money to yourself") ||
                                                      invalidOpEx.Message.Contains("inactive") ||
                                                      invalidOpEx.Message.Contains("frozen") ||
                                                      invalidOpEx.Message.Contains("already banned") ||
                                                      invalidOpEx.Message.Contains("already frozen") ||
                                                      invalidOpEx.Message.Contains("not currently frozen") => 
                ErrorResponse.BadRequest(invalidOpEx.Message),
                
            ArgumentException argEx => ErrorResponse.BadRequest(argEx.Message),
            
            _ => ErrorResponse.InternalServerError("An internal server error occurred")
        };

        context.Response.StatusCode = response.StatusCode;

         var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
         {
             PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
             Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
         });

        await context.Response.WriteAsync(jsonResponse);
    }
}

public static class GlobalExceptionHandlerExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionHandlerMiddleware>();
    }
}
