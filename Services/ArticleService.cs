using Microsoft.EntityFrameworkCore;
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
    
    public  async Task<List<Article>> AllArticles()
    {
        return await _db.Articles.Include(a => a.Category).ToListAsync();
    }
}