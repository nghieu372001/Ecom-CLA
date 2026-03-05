
using ErrorOr;

namespace Ecom.Domain.Errors;

public static partial class DomainErrors
{
    public static class Role
    {
        //Role
        public static Error NotFound => Error.NotFound(
            code: "Role.NotFound",
            description: "Role not found"
        );
    }
}