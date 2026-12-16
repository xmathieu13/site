using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using site.Dtos;

namespace site.Services;

public class AccountService
{
    private UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly JwtService _jwtService;
    
    public AccountService(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager,JwtService jwtService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        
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
        return await _signInManager.PasswordSignInAsync(username,password, false,  true);
    }

    public async Task Logout()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<string?> LoginApi(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return null;
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtService.CreateToken(user, roles);
            return token;
        }
        
        return null;
    }

    public async Task<UserDto?> Me(ClaimsPrincipal principal)
    {
        var user = await _userManager.GetUserAsync(principal);
        if (user != null)
        {
            return new UserDto(user.Email, user.UserName);
        }

        return null;

    }

}