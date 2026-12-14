using site.Services;

namespace site.Pages;

using site.Data;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class ArticlesModel :PageModel
{
    private readonly ArticleService  _articleService;
    public  ArticlesModel(ArticleService articleService) 
    {
        _articleService = articleService;
    }

    public List<Category> Categories = [];
    public List<Article> Articles = [];

    [BindProperty]
    [Required(ErrorMessage = "Contenu manquant")]
    public string Text{get;set;} = "";

    [BindProperty]
    public int CategoryId {get;set;}
    public async Task OnGet()
    {
        Categories = await _articleService.AllCategories();
        Articles = await _articleService.AllArticles();
    }

    public async Task<IActionResult> OnPostCreate()
    {
        if (!User.IsInRole("Admin")) return Forbid();
        
        if (!ModelState.IsValid)
        {
            await this.OnGet();
            return Page();
        }

        if (!await _articleService.CreateArticle(Text, CategoryId))
        {
            ModelState.AddModelError("Erreur","La categorie n'existe pas");
            await this.OnGet();
            return Page();
        }
        
        return RedirectToPage("Articles");
    }

    public async Task<IActionResult> OnPostDelete(int id)
    {
        if (!User.IsInRole("Admin")) return Forbid();
        var result = await _articleService.DeleteArticle(id);
        if (!result)
        {
            ModelState.AddModelError("Erreur","L'article n'existe plus");
            await this.OnGet();
            return Page();
        }
        
        return RedirectToPage("Articles");
    }
}