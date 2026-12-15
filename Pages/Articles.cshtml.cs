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
    public int TotalPage;
    public int CurrentPage;

    [BindProperty]
    [Required(ErrorMessage = "Contenu manquant")]
    public string Text{get;set;} = "";

    [BindProperty]
    public int CategoryId {get;set;}
    public async Task OnGet(int pageNumber=1)
    {
        Categories = await _articleService.AllCategories();
        var result = await _articleService.AllArticles(pageNumber);
        Articles = result.Articles;
        TotalPage = result.TotalPages;
        CurrentPage = Math.Max(pageNumber, 1);
    }

    public async Task<IActionResult> OnPostCreate(int pageNumber =1)
    {
        if (!User.IsInRole("Admin")) return Forbid();
        
        if (!ModelState.IsValid)
        {
            await this.OnGet(pageNumber);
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

    public async Task<IActionResult> OnPostDelete(int id,int pageNumber =1)
    {
        if (!User.IsInRole("Admin")) return Forbid();
        var result = await _articleService.DeleteArticle(id);
        if (!result)
        {
            ModelState.AddModelError("Erreur","L'article n'existe plus");
            await this.OnGet(pageNumber);
            return Page();
        }
        
        return RedirectToPage("Articles");
    }
}