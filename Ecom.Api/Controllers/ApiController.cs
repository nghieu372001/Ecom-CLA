
using System.Diagnostics;
using Ecom.Api.Common.Errors;
using Ecom.Api.Common.Localization;
using Ecom.Api.Resources;
using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Ecom.Api.Controllers
{
    [ApiController]
    public class ApiController : ControllerBase
    {
        private IErrorLocalizer? _errorLocalizer;
        protected IErrorLocalizer ErrorLocalizer => _errorLocalizer ??= HttpContext.RequestServices.GetRequiredService<IErrorLocalizer>();

        protected IActionResult Problem(List<Error> errors)
        {
            if (errors.Count is 0)
            {
                return Problem();
            }

            // Những error đến từ FluentValidator sẽ có type là ErrorType.Validation
            if (errors.All(error => error.Type == ErrorType.Validation))
            {
                return ValidationProblem(errors);
            }

            return Problem(errors[0]);
        }

        #region Private Method
        private IActionResult Problem(Error error)
        {
            var statusCode = ErrorResponseHelper.GetStatusCode(error.Type);
            var localizedTitle = GetLocalizedTitle(error.Type);
            var localizedMessage = ErrorLocalizer.Localize(error);

            var response = ErrorResponseFactory.CreateSingleErrorResponse(
                error,
                HttpContext,
                localizedTitle,
                localizedMessage);

            return new ObjectResult(response) { StatusCode = statusCode };
        }


        private IActionResult ValidationProblem(List<Error> errors)
        {
            var groupedErrors = ErrorResponseFactory.GroupValidationErrors(
                errors,
                e => ErrorLocalizer.Localize(e));

            var localizedTitle = GetLocalizedTitle(ErrorType.Validation);

            var response = ErrorResponseFactory.CreateValidationErrorResponse(
                groupedErrors,
                HttpContext,
                localizedTitle);

            return new ObjectResult(response)
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        }

        private string GetLocalizedTitle(ErrorType errorType)
        {
            var titleKey = errorType.ToString();
            var localizer = HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<ErrorMessages>>();

            var localizedString = localizer[titleKey];
            return localizedString.ResourceNotFound
                ? ErrorResponseHelper.GetTitle(errorType)
                : localizedString.Value;
        }

        #endregion
    }
}

