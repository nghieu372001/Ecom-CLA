
using ErrorOr;

namespace Ecom.Api.Common.Errors;

public static class ErrorResponseFactory
{
    public static object CreateSingleErrorResponse(
            Error error,
            HttpContext httpContext,
            string localizedTitle,
            string localizedMessage)
    {
        var statusCode = ErrorResponseHelper.GetStatusCode(error.Type);
        var category = ErrorResponseHelper.GetErrorCategory(error.Code);

        return new
        {
            type = ErrorResponseHelper.GetTypeUrl(statusCode),
            title = localizedTitle,
            status = statusCode,
            instance = ErrorResponseHelper.GetInstance(httpContext),
            errors = new Dictionary<string, object[]>
            {
                [category] = new[]
                {
                        new
                        {
                            code = error.Code,
                            message = localizedMessage
                        }
                    }
            },
            traceId = ErrorResponseHelper.GetTraceId(httpContext),
            timestamp = DateTime.UtcNow
        };
    }


    public static object CreateValidationErrorResponse(
            Dictionary<string, object[]> groupedErrors,
            HttpContext httpContext,
            string localizedTitle)
    {
        return new
        {
            type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            title = localizedTitle,
            status = StatusCodes.Status400BadRequest,
            instance = ErrorResponseHelper.GetInstance(httpContext),
            errors = groupedErrors,
            traceId = ErrorResponseHelper.GetTraceId(httpContext),
            timestamp = DateTime.UtcNow
        };
    }

    public static object CreateExceptionErrorResponse(
            Exception exception,
            HttpContext httpContext)
    {
        var statusCode = ErrorResponseHelper.GetStatusCode(exception);
        var errorCode = GetErrorCode(exception);
        var errorMessage = GetExceptionDetail(exception);
        var category = ErrorResponseHelper.GetErrorCategory(errorCode);

        return new
        {
            type = ErrorResponseHelper.GetTypeUrl(statusCode),
            title = ErrorResponseHelper.GetTitle(exception),
            status = statusCode,
            instance = ErrorResponseHelper.GetInstance(httpContext),
            errors = new Dictionary<string, object[]>
            {
                [category] = new[]
                {
                        new
                        {
                            code = errorCode,
                            message = errorMessage
                        }
                    }
            },
            traceId = ErrorResponseHelper.GetTraceId(httpContext),
            timestamp = DateTime.UtcNow
        };
    }

    public static Dictionary<string, object[]> GroupValidationErrors(
            List<Error> errors,
            Func<Error, string> messageLocalizer)
    {
        return errors
            .GroupBy(e =>
                e.Metadata is not null &&
                e.Metadata.TryGetValue("PropertyName", out var p) &&
                p is string s && !string.IsNullOrWhiteSpace(s)
                    ? s
                    : ErrorResponseHelper.GetErrorCategory(e.Code))
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => new
                {
                    code = e.Code,
                    message = messageLocalizer(e)
                }).ToArray() as object[]
            );
    }

    #region Private Helpers

    private const string UnhandledExceptionMsg = "An unhandled exception occurred while processing the request";

    private static string GetErrorCode(Exception ex) => ex switch
    {
        ArgumentNullException => "Request.ArgumentNull",
        ArgumentException => "Request.InvalidArgument",
        KeyNotFoundException => "Common.NotFound",
        UnauthorizedAccessException => "Auth.Unauthorized",
        InvalidOperationException => "Request.InvalidOperation",
        _ => "Server.UnhandledException"
    };

    private static string GetExceptionDetail(Exception exception) => exception switch
    {
        ArgumentException or ArgumentNullException or InvalidOperationException => exception.Message,
        KeyNotFoundException => "The requested resource was not found",
        UnauthorizedAccessException => "Unauthorized access",
        _ => UnhandledExceptionMsg
    };

    #endregion
}