using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace site.Pages;

public class Upload(IWebHostEnvironment environment) : PageModel
{
    [BindProperty]
    public IFormFile? Fichier { get; set; }
    
    public string? NomFichier { get; set; }
    public async Task OnGet()
    {
        
    }
    
    public async Task<IActionResult> OnPost()
    {
        var authorized = new string[] { ".jpg", ".png",".pdf" };
        if (Fichier == null || Fichier.Length == 0 || Fichier.Length > 2 * 1024 * 1024 )
        {
            ModelState.AddModelError("Erreur","Fichier trop grand");
            await this.OnGet();
            return Page();
        }
        
        var extension = Path.GetExtension(Fichier.FileName);
        if (!authorized.Contains(extension.ToLowerInvariant()))
        {
            ModelState.AddModelError("Erreur","Extension non prise en charge");
            await this.OnGet();
            return Page();
        }
        var name = Guid.NewGuid() +  extension;
        var directory = environment.WebRootPath + "/uploads/";
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        await using var stream = System.IO.File.Create(directory + name);
        await Fichier.CopyToAsync(stream);
        NomFichier = name;
        await this.OnGet();
        return Page();
    }
}