

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Data;
namespace site.Pages;
public class UpdateModel : PageModel
{
    private readonly AppDbContext _db;
    public UpdateModel(AppDbContext db)
    {
        _db = db;
    }
    public async Task<IActionResult> OnGet(int id)
    {
        var cat = await _db.Categories.FindAsync(id);

        if(cat == null)
        {
            return NotFound();
        }
        Name = cat.Name;
        return Page();
    }

    [BindProperty]
    [Required(ErrorMessage = "Texte manquant")]
    public string Name{get;set;} = "";
    public async Task<IActionResult> OnPost(int id)
    {
        if (!ModelState.IsValid)
        {
        
            return Page();
        }
        var update = await _db.Categories.FindAsync(id);
    
        if(await _db.Categories.AnyAsync(c =>c.Name == Name && c.Id != id))
        {
            ModelState.AddModelError("Erreur","La categorie existe déjà");
        
            return Page();
        }
        if(update != null)
        {
        
            update.Name = Name;
            await _db.SaveChangesAsync();
        }
        return RedirectToPage("Categories");
    }
}