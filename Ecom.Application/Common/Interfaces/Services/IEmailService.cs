

using Ecom.Application.Common.Models;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Services;

public interface IEmailService
{
    Task<ErrorOr<bool>> SendEmailAsync(SendEmailRequest model, CancellationToken cancellationToken = default);
}