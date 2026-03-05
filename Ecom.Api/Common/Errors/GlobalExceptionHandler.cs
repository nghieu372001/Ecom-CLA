
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api.Common.Errors
{
    public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

            var problemDetails = CreateProblemDetails(httpContext, exception);

            httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception
            });
        }

        private ProblemDetails CreateProblemDetails(HttpContext httpContext, Exception exception)
        {
            var statusCode = ErrorResponseHelper.GetStatusCode(exception);
            var response = ErrorResponseFactory.CreateExceptionErrorResponse(exception, httpContext);

            // Convert anonymous object to ProblemDetails
            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = ErrorResponseHelper.GetTitle(exception),
                Type = ErrorResponseHelper.GetTypeUrl(statusCode),
                Instance = ErrorResponseHelper.GetInstance(httpContext)
            };

            // Use reflection to copy extensions from anonymous object
            var responseType = response.GetType();
            var errorsProperty = responseType.GetProperty("errors");
            var traceIdProperty = responseType.GetProperty("traceId");
            var timestampProperty = responseType.GetProperty("timestamp");

            if (errorsProperty != null)
                problemDetails.Extensions["errors"] = errorsProperty.GetValue(response);

            if (traceIdProperty != null)
                problemDetails.Extensions["traceId"] = traceIdProperty.GetValue(response);

            if (timestampProperty != null)
                problemDetails.Extensions["timestamp"] = timestampProperty.GetValue(response);

            return problemDetails;
        }

    }
}