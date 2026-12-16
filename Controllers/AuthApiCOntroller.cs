using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using site.Dtos;
using site.Services;

namespace site.Controllers;
[ApiController]
[Route("api")]
public class AuthApiController(AccountService accountService) : ControllerBase
{
   [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var token = await accountService.LoginApi(loginDto);
        if (token != null)
        {
            Response.Cookies.Append("BEARER", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Path = "/"
            });
            return Ok("Success");
        }
        return Unauthorized(); 
    }
    
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("BEARER", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/"
        });
        return NoContent();
    }
    [Authorize(AuthenticationSchemes = "Jwt")]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var dto = await accountService.Me(User);
        if (dto ==null)
        {
            return Unauthorized();
        }
        return Ok(dto);
    }
}