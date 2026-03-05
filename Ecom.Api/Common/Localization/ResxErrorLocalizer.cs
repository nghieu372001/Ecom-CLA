

using Ecom.Api.Resources;
using ErrorOr;
using Microsoft.Extensions.Localization;

namespace Ecom.Api.Common.Localization;

public class ResxErrorLocalizer : IErrorLocalizer
{
    private readonly IStringLocalizer<ErrorMessages> _localizer;
    private readonly ILogger<ResxErrorLocalizer> _logger;

    public ResxErrorLocalizer(
        IStringLocalizer<ErrorMessages> localizer,
        ILogger<ResxErrorLocalizer> logger)
    {
        _localizer = localizer;
        _logger = logger;
    }

    public string Localize(Error error)
    {
        // 1. Lấy localized string từ resource file
        var localizedString = _localizer[error.Code];

        // 2. Nếu không tìm thấy, fallback về description hoặc code
        if (localizedString.ResourceNotFound)
        {
            _logger.LogWarning("Localization key not found for error code: {ErrorCode}. Using fallback.", error.Code);

            return !string.IsNullOrWhiteSpace(error.Description) ? error.Description : error.Code;
        }

        // 3. Nếu không có metadata, trả về message gốc
        if (error.Metadata is null || error.Metadata.Count == 0)
        {
            return localizedString.Value;
        }

        // 4. Replace tất cả placeholders từ metadata
        return ReplacePlaceholders(localizedString.Value, error.Metadata, error.Code);
    }


    private string ReplacePlaceholders(string message, IReadOnlyDictionary<string, object> metadata, string errorCode)
    {
        try
        {
            var result = message;

            foreach (var (key, value) in metadata)
            {
                var placeholder = $"{{{key}}}";

                if (result.Contains(placeholder))
                {
                    var formattedValue = FormatValue(value);
                    result = result.Replace(placeholder, formattedValue);
                }
            }

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error replacing placeholders for error code: {ErrorCode}. Message: {Message}", errorCode, message);
            return message;
        }
    }

    private static string FormatValue(object value)
    {
        return value switch
        {
            null => string.Empty,

            // DateTime formatting
            DateTime dt => dt.ToString("g"), // Short date/time: "12/31/2024 11:59 PM"
            DateTimeOffset dto => dto.ToString("g"),

            // Number formatting
            decimal d => d.ToString("N0"), // With thousand separators: "1,234"
            double db => db.ToString("N2"), // 2 decimal places: "1,234.56"
            float f => f.ToString("N2"),
            int i => i.ToString("N0"),
            long l => l.ToString("N0"),

            // Boolean
            bool b => b.ToString().ToLower(),

            // Default - just convert to string
            _ => value.ToString() ?? string.Empty
        };
    }
}