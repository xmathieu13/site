
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Data;
using site.Services;

namespace site.Pages;
[Authorize(Roles = "Admin")]
public class CategoriesModel :PageModel
{
    private readonly AppDbContext _db;
    private readonly CategoryService _categoryService;
    public  CategoriesModel(AppDbContext db,CategoryService categoryService)
    {
       _db = db;  
       _categoryService = categoryService;
    }
    public List<Category> Categorys {get;set;} =[];
    public async Task OnGet()
    {
       Categorys = await _db.Categories.ToListAsync();
    }
    
   [BindProperty]
   [Required(ErrorMessage = "Nom obligatoire")]
   public string Name {get;set;} ="";
    public async Task<IActionResult> OnPostCreate()
   {
      if (!ModelState.IsValid)
      {
         await this.OnGet();
         return Page();
      }
      if(await _categoryService.ExistingCategory(Name,null))
        {
            ModelState.AddModelError("Erreur","La categorie existe déja");
            await this.OnGet();
            return Page();
        }
      await _categoryService.CreateCategory(Name);
   
      return RedirectToPage("Categories");
   }

   public async Task<IActionResult> OnPostDelete(int id)
   {
      if (!await _categoryService.DeleteCategory(id))
      {
         ModelState.Clear();
         ModelState.AddModelError("Erreur","La categorie contient des articles");
         await this.OnGet();
         return Page();
      }

      return RedirectToPage("Categories");
   }


}