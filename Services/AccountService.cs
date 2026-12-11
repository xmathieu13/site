using Microsoft.AspNetCore.Identity;

namespace site.Services;

public class AccountService
{
    private UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    public AccountService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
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

    public async Task<SignInResult> Login(string username, string password)
    {
        return await _signInManager.PasswordSignInAsync(username,password, false,  false);
    }

    public async Task Logout()
    {
        await _signInManager.SignOutAsync();
    }

}