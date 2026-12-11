using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Services;

namespace site.Pages;

public class LogoutModel :PageModel
{
    private readonly AccountService _accountService;
    public LogoutModel(AccountService accountService)
    {
        _accountService = accountService;
    }

    public async Task<IActionResult> OnPost()
    {
        await _accountService.Logout();
        return RedirectToPage("Login");
    }
}