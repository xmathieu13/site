using Microsoft.EntityFrameworkCore;
using site.Data;

namespace site.Services;

public class CategoryService
{
    private readonly AppDbContext _dbContext;
    
    public CategoryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistingCategory(string name, int? exludedId)
    {
        return await _dbContext.Categories.AnyAsync(c => c.Name == name && c.Id != exludedId);
    }

    public async Task<bool> HasArticle(int idCategory)
    {
        return await _dbContext.Articles.AnyAsync(a => a.CategoryId == idCategory);
    }
    public async Task CreateCategory(string name)
    {
        var cat = new Category
        {
            Name = name
        };
        _dbContext.Categories.Add(cat);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteCategory(int id)
    {
        var category = await _dbContext.Categories.FindAsync(id);
        if (category == null)
        {
            return false;
        }

        if (await this.HasArticle(category.Id))
        {
            return false;
        }

        _dbContext.Categories.Remove(category);
        await _dbContext.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> UpdateCategory(int id, string name)
    {
        var category = await _dbContext.Categories.FindAsync(id);
        if (category == null)
        {
            return false;
        }

        if (await this.ExistingCategory(name, id))
        {
            return false;
        }
        
        category.Name = name;
        await _dbContext.SaveChangesAsync();
        
        return true;
        
    }

    public async Task<List<Category>> AllCategory()
    {
        return await _dbContext.Categories.ToListAsync();
    }
}