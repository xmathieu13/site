
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Services;

namespace site.Pages;

public class LoginModel : PageModel
{
    private AccountService  _accountService;
    
    public LoginModel(AccountService accountService)
    {
        _accountService = accountService;
        
    }
    [BindProperty]
    [Required(ErrorMessage = "Password is required")]
    public string Password {get;set;} ="";
    
    [BindProperty]
    [Required(ErrorMessage = "Username is required")]
    public string Username {get;set;} ="";
    
    
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("Erreur","Veuillez corriger les erreurs");
            return Page();
        }
        var result = await _accountService.Login(Username, Password);
        if (result.Succeeded)
        {
            return RedirectToPage("Articles");
        }
        else
        {
            ModelState.AddModelError("Erreur","Identifiants incorrects");
            return Page();
        }
    }


    public async Task<IActionResult> OnPostLogout()
    {
        await _accountService.Logout();
        return RedirectToPage("Login");
    }
}