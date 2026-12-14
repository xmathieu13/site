using Microsoft.AspNetCore.Identity;

namespace site.Services;

public class FrenchIdentityErrorDescriber :IdentityErrorDescriber
{
    public override IdentityError DuplicateUserName(string userName) => new()
    {
        Code = nameof(DuplicateUserName),
        Description = "Username déjà utilisé"
    };

    public override IdentityError DuplicateEmail(string email) => new()
    {
        Code = nameof(DuplicateEmail),
        Description = "Email déjà utilisé"
    };
}