

using Ecom.Application.Common.Results;
using Ecom.Domain.Entities;
using Mapster;

namespace Ecom.Application.Common.Mappings;

public class AuthenticationMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AppUser, UserResult>().MapWith(src => new UserResult(
                  src.Id,
                  src.Email ?? "",
                  src.UserName ?? "",
                  src.AvatarUrl ?? "",
                  src.PhoneNumber ?? "",
                  src.Status
              ));
    }
}