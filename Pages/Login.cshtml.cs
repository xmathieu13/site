
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Services;

namespace site.Pages;

public class LoginModel : PageModel
{
    private AccountService  _accountService;
    private IConfiguration _configuration;
    
    public LoginModel(AccountService accountService, IConfiguration configuration)
    {
        _accountService = accountService;
        _configuration = configuration;
        
    }
    [BindProperty]
    [Required(ErrorMessage = "Mot de passe requis")]
    public string Password {get;set;} ="";
    
    [BindProperty]
    [Required(ErrorMessage = "Pseudo requis")]
    public string Username {get;set;} ="";
    
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl {get;set;}
    public async Task<IActionResult> OnPostAsync()
    {
        var duration = _configuration.GetValue<int>("Reglages:TimeBlocked");
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("Erreur","Veuillez corriger les erreurs");
            return Page();
        }
        var result = await _accountService.Login(Username, Password);
        if (result.IsLockedOut)
        {
            ModelState.AddModelError("Erreur",$"Compte bloqué pendant {duration} minutes");
            return Page();
        }
        if (result.Succeeded)
        {
            if (ReturnUrl != null && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }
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