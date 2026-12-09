namespace site.Pages;

using site.Data;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class ArticlesModel :PageModel
{
    private readonly AppDbContext _db;
    public  ArticlesModel(AppDbContext db) 
    {
        _db = db;
    }

    public List<Category> categories = [];
    public List<Article> articles = [];

    [BindProperty]
    [Required(ErrorMessage = "Contenu manquant")]
    public string content{get;set;} = "";

    [BindProperty]
    public int CategoryId {get;set;}
    public void OnGet()
    {
        categories = _db.Categories.ToList();
        articles = _db.Articles.Include(a => a.Category).ToList();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            this.OnGet();
            return Page();
        }
        var article = new Article
        {
            Content = content,
            CategoryId =  CategoryId
        };
        _db.Articles.Add(article);
        _db.SaveChanges();
        return RedirectToPage("Articles");
    }
}