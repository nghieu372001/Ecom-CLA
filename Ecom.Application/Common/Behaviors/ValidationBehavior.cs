using ErrorOr;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace Ecom.Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
            where TResponse : IErrorOr
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
            {
                return await next();
            }

            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(_validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

            var validationFailures = validationResults
                .SelectMany(result => result.Errors)
                .Where(failure => failure is not null)
                .Distinct(ValidationFailureComparer.Instance)
                .ToList();

            if (validationFailures.Count == 0)
            {
                return await next();
            }

            //Error.Validation từ ErrorOr, error của 1 List này đều sẽ có type là Error.Validation
            var errors = validationFailures.Select(f =>
            {
                var metadata = new Dictionary<string, object>
                {
                    ["PropertyName"] = f.PropertyName
                };

                if (f.CustomState is not null)
                {
                    var props = f.CustomState.GetType().GetProperties();

                    foreach (var prop in props)
                    {
                        var value = prop.GetValue(f.CustomState);
                        if (value is not null)
                        {
                            metadata[prop.Name] = value;
                        }
                    }
                }

                return Error.Validation(
                    code: string.IsNullOrWhiteSpace(f.ErrorCode) ? f.PropertyName : f.ErrorCode,
                    description: f.ErrorMessage,
                    metadata: metadata
                );
            }).ToList();

            return CreateErrorResponse(errors);
        }

        private static TResponse CreateErrorResponse(List<Error> errors)
        {
            // ErrorOr có implicit conversion từ List<Error>
            return (dynamic)errors;
        }

        private sealed class ValidationFailureComparer : IEqualityComparer<ValidationFailure>
        {
            public static ValidationFailureComparer Instance { get; } = new();

            public bool Equals(ValidationFailure? x, ValidationFailure? y)
            {
                if (ReferenceEquals(x, y))
                {
                    return true;
                }

                if (x is null || y is null)
                {
                    return false;
                }

                return x.PropertyName == y.PropertyName && x.ErrorMessage == y.ErrorMessage;
            }

            public int GetHashCode(ValidationFailure obj)
            {
                return HashCode.Combine(obj.PropertyName, obj.ErrorMessage);
            }
        }
    }
}