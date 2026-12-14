using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using site.Data;
using site.Services;

namespace site.Pages;

[Authorize(Roles = "Admin")]
public class OneArticle : PageModel
{
    private readonly ArticleService _articleService;
    private readonly CategoryService _categoryService;
    public OneArticle(ArticleService articleService,CategoryService categoryService)
    {
        _articleService = articleService;
        _categoryService = categoryService;
    }
    public Article? OneArticleView {get;set;}
    public List<Category> Categories { get; set; } = [];
    
    [BindProperty]
    [Required(ErrorMessage = "Le contenu ne peut etre vide")]
    public string Text {get;set;} = "";
    [BindProperty]
    [Required(ErrorMessage = "Une categorie est obligatoire")]
    public int? IdCategory {get;set;}
    public async Task<IActionResult> OnGet(int id)
    {
        OneArticleView = await _articleService.OneArticle(id);
        
        if (OneArticleView == null)
        {
            return NotFound();
        }
        Categories = await _categoryService.AllCategory();
        Text = OneArticleView.Content;
        IdCategory = OneArticleView.CategoryId;
        return Page();
    }

    public async Task<IActionResult> OnPost(int id)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("Erreur","Le contenu ne peut pas être vide");
            await this.OnGet(id);
            return Page();
        }

        var result = await _articleService.UpdateArticle(id, Text,IdCategory);
        if (!result)
        {
            ModelState.AddModelError("Erreur","L'article ou la catégorie n'existe pas.");
            await this.OnGet(id);
            return Page();
        }

        return RedirectToPage("Articles");
    }
}