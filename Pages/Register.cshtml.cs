using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Services;

namespace site.Pages;

public class RegisterModel:PageModel
{
    private readonly RegisterService _registerService;
    public RegisterModel(RegisterService registerService)
    {
        _registerService = registerService;
    }

    public void OnGet()
    {
        
    }
    [BindProperty]
    [Required(ErrorMessage = "Pas le bon nom")]
    public string UserName { get; set; } = string.Empty;
    
    [BindProperty]
    [Required(ErrorMessage = "Email manquant ou mal formé")]
    [EmailAddress(ErrorMessage ="Un mail !! avec @")]
    public string Email { get; set; } = string.Empty;
    
    [BindProperty]
    [Required(ErrorMessage = "Ce n'est pas bon")]
    public string Password { get; set; } = string.Empty;
    
    
    [BindProperty]
    [Required(ErrorMessage = "Ce n'est pas bon 2x")]
    public string SecondPassword { get; set; } = string.Empty;
    
    public async Task<IActionResult> OnPost()
    {
        if (!ModelState.IsValid)
        {
             this.OnGet();
            ModelState.AddModelError("Erreur","Veuillez corriger les erreurs");
            return Page();
        }

        if (SecondPassword != Password)
        {
             this.OnGet();
            ModelState.AddModelError("Erreur","Les mots de passe ne correspondent pas");
            return Page();
        }

        var result = await _registerService.AddUser(Email, Password, UserName);
        if (!result.Succeeded)
        { 
            this.OnGet();
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return Page();
        }
        return  RedirectToPage("Articles");
    }
}