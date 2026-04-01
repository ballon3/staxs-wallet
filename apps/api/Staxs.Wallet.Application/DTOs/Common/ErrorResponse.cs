namespace Staxs.Wallet.Application.DTOs.Common;

public class ErrorResponse
{
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public int StatusCode { get; set; }
    public Dictionary<string, string[]>? ValidationErrors { get; set; }

    public static ErrorResponse BadRequest(string message, Dictionary<string, string[]>? validationErrors = null)
    {
        return new ErrorResponse
        {
            Message = message,
            StatusCode = 400,
            ValidationErrors = validationErrors
        };
    }

    public static ErrorResponse Unauthorized(string message = "Unauthorized access")
    {
        return new ErrorResponse
        {
            Message = message,
            StatusCode = 401
        };
    }

    public static ErrorResponse Forbidden(string message = "Forbidden")
    {
        return new ErrorResponse
        {
            Message = message,
            StatusCode = 403
        };
    }

    public static ErrorResponse NotFound(string message = "Resource not found")
    {
        return new ErrorResponse
        {
            Message = message,
            StatusCode = 404
        };
    }

    public static ErrorResponse InternalServerError(string message = "An internal server error occurred")
    {
        return new ErrorResponse
        {
            Message = message,
            StatusCode = 500
        };
    }
}