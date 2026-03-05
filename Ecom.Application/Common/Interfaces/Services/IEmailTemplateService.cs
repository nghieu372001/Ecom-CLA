using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using ErrorOr;

namespace Ecom.Application.Common.Interfaces.Services;

public interface IEmailTemplateService
{
    ErrorOr<string> RenderTemplateEmail(AppUser user, string code, TokenPurpose type);
}