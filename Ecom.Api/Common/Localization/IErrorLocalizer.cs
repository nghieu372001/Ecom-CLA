

using ErrorOr;

namespace Ecom.Api.Common.Localization;

public interface IErrorLocalizer
{
    string Localize(Error error);
}