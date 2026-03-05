

using System.Diagnostics;
using ErrorOr;

namespace Ecom.Api.Common.Errors;


public static class ErrorResponseHelper
{

    public static string GetErrorCategory(string errorCode)
    {
        var dotIndex = errorCode.IndexOf('.');
        return dotIndex > 0 ? errorCode.Substring(0, dotIndex) : errorCode;
    }


    //ErrorType:
    // + Lỗi có chủ đích - được xử lý trong business logic
    // + Validation errors - từ FluentValidation
    // + Domain errors - từ Domain layer
    // + Expected errors - lỗi mong đợi, có thể xảy ra

    public static int GetStatusCode(ErrorType errorType) => errorType switch
    {
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        _ => StatusCodes.Status500InternalServerError
    };


    public static string GetTitle(ErrorType errorType) => errorType switch
    {
        ErrorType.Conflict => "Conflict",
        ErrorType.Validation => "Validation Error",
        ErrorType.NotFound => "Not Found",
        ErrorType.Unauthorized => "Unauthorized",
        ErrorType.Forbidden => "Forbidden",
        _ => "Internal Server Error"
    };


    // Exception:  Từ Infrastructure layer hoặc unhandled exceptions
    public static int GetStatusCode(Exception exception) => exception switch
    {
        ArgumentNullException => StatusCodes.Status400BadRequest,
        ArgumentException => StatusCodes.Status400BadRequest,
        KeyNotFoundException => StatusCodes.Status404NotFound,
        UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
        InvalidOperationException => StatusCodes.Status400BadRequest,
        _ => StatusCodes.Status500InternalServerError
    };

    public static string GetTitle(Exception exception) => exception switch
    {
        ArgumentNullException => "Bad Request",
        ArgumentException => "Bad Request",
        KeyNotFoundException => "Not Found",
        UnauthorizedAccessException => "Unauthorized",
        InvalidOperationException => "Bad Request",
        _ => "Internal Server Error"
    };

    public static string GetTypeUrl(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
        StatusCodes.Status401Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
        StatusCodes.Status403Forbidden => "https://tools.ietf.org/html/rfc9110#section-15.5.4",
        StatusCodes.Status404NotFound => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
        StatusCodes.Status409Conflict => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
        StatusCodes.Status500InternalServerError => "https://tools.ietf.org/html/rfc9110#section-15.6.1",
        _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1"
    };

    public static string GetTraceId(HttpContext httpContext)
    {
        return Activity.Current?.Id ?? httpContext.TraceIdentifier;
    }

    public static string GetInstance(HttpContext httpContext)
    {
        return $"{httpContext.Request.Method} {httpContext.Request.Path}";
    }
}