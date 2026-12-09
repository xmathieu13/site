
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using site.Data;

namespace site.Pages;
public class CategoriesModel :PageModel
{
    private readonly AppDbContext _db;
    public  CategoriesModel(AppDbContext db)
    {
       _db = db;  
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
      if(await _db.Categories.AnyAsync(c =>c.Name == Name))
        {
            ModelState.AddModelError("Erreur","La categorie existe déja");
            await this.OnGet();
            return Page();
        }
      var cat = new Category
      {
         Name = Name
      };
      _db.Categories.Add(cat);
      await _db.SaveChangesAsync();
   
      return RedirectToPage("Categories");
   }

   public Category? cat = null;
   
   public async Task<IActionResult> OnPostDelete(int id)


   {
      cat = await _db.Categories.FindAsync(id);
      if(cat != null)
      {
       
         if(await _db.Articles.Where(a=> a.CategoryId == cat.Id).CountAsync() !=0)
         {
            ModelState.AddModelError("Erreur","La categorie contient des articles");
            await this.OnGet();
            return Page();
         }
         else{

             _db.Remove(cat);
            await _db.SaveChangesAsync();
         }
      }
   
      return RedirectToPage("Categories");
   }


}