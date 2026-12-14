

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Data;
using site.Services;

namespace site.Pages;
[Authorize(Roles = "Admin")]
public class UpdateModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly CategoryService _categoryService;
    public UpdateModel(AppDbContext db,CategoryService categoryService)
    {
        _db = db;
        _categoryService = categoryService;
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
        if (!ModelState.IsValid) {
        
            return Page();
        }
        if(!await _categoryService.UpdateCategory(id,Name))
        {
            ModelState.AddModelError("Erreur","La categorie existe déjà");
        
            return Page();
        }
        
        return RedirectToPage("Categories");
    }
}