using Microsoft.AspNetCore.Identity;

namespace site.Services;

public class RegisterService
{
    private UserManager<IdentityUser> _userManager;
    public RegisterService(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }
    
    public async Task<IdentityResult> AddUser(string email, string password,string username)
    {
        var user = new IdentityUser
        {
            UserName = username,
            Email = email,
        };
        
        return await _userManager.CreateAsync(user, password);
    }
}