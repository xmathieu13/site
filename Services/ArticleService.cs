using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;
using site.Data;

namespace site.Services;

public class ArticleService
{
    private readonly AppDbContext _db;
    public ArticleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CreateArticle(string content, int idCategory)
    {
        var categoryExist = await _db.Categories.AnyAsync(c => c.Id == idCategory);
        if (!categoryExist) {
            
            return false;
        }
        var article = new Article
        {
            Content = content,
            CategoryId =  idCategory
        };
        _db.Articles.Add(article);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<Category>> AllCategories()
    {
        return await _db.Categories.ToListAsync();
    }
    
    public  async Task <PagesResult> AllArticles(int page, int articlePerPage = 10)
    {
        var oldPage = Math.Max(page,1) - 1;
        var count = await _db.Articles.CountAsync();
        var totalPages = (int)Math.Ceiling((double)count / articlePerPage);
        var articles = await _db.Articles.Include(a => a.Category).OrderByDescending(a=>a.Id).Skip(oldPage*articlePerPage).Take(articlePerPage).ToListAsync();
        return new PagesResult(articles,totalPages);
    }
    
    public async Task<bool> DeleteArticle(int articleId)
    {
        var article = await _db.Articles.FindAsync(articleId);
        if (article == null)
        {
            return false;
        }
        _db.Remove(article);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Article?> OneArticle(int articleId)
    {
        return await _db.Articles.Include(a => a.Category).FirstOrDefaultAsync(a => a.Id == articleId);
    }

    public async Task<bool> UpdateArticle(int id, string content, int? categoryId)
    {
        var article = await _db.Articles.FindAsync(id);
        var category = await _db.Categories.FindAsync(categoryId);
        if (article == null || category == null)
        {
            return false;
        }

        article.Content = content;
        article.CategoryId = categoryId;
        await _db.SaveChangesAsync();
        return true;
    }
}