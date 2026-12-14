using Microsoft.EntityFrameworkCore;
using site.Data;
using site.Services;

namespace site.Tests;

public class CategoryServiceTests
{
    [Fact]
    public async Task ExistingCategory_RenvoieTrue_QuandLeNomExiste()
    {
        var db = this.AppDbContext();

        var cat = new Category
        {
            Name = "Mathieu",
        };
		db.Categories.Add(cat);
		await db.SaveChangesAsync();

        var service = new CategoryService(db);
		
		var existingCategory = await service.ExistingCategory(cat.Name,null);
		Assert.True(existingCategory);
    }

    [Fact]
    public async Task ExistingCategory_RenvoieFalse()
    {
        var db = this.AppDbContext();
        var cat = this.Cat();
        db.Categories.Add(cat);
        await db.SaveChangesAsync();

        var service = new CategoryService(db);
		
        var existingCategory = await service.ExistingCategory("bob",8);
        Assert.False(existingCategory);
    }

    [Fact]
    public async Task SameExistingCategorySameId()
    {
        var db = this.AppDbContext();

        var cat = this.Cat();
        db.Categories.Add(cat);
        await db.SaveChangesAsync();

        var service = new CategoryService(db);
		
        var existingCategory = await service.ExistingCategory(cat.Name,cat.Id);
        Assert.False(existingCategory);
        
    }

    [Fact]
    public async Task AsyncDeleteCategoryNotExist()
    {
        var db = this.AppDbContext();
        var cat = this.Cat();
        db.Categories.Add(cat);
        await db.SaveChangesAsync();
        var service = new CategoryService(db);
        Assert.False(await service.DeleteCategory(9));
    }

    [Fact]
    public async Task DeleteCategoryWithArticle()
    {
        var db = this.AppDbContext();
        var cat = this.Cat();
        db.Categories.Add(cat);
        await db.SaveChangesAsync();
        var article = new Article
        {
            Content = "Test",
            CategoryId = cat.Id
        };
        db.Articles.Add(article);
        await db.SaveChangesAsync();
        var service = new CategoryService(db);
        Assert.False(await service.DeleteCategory(cat.Id));
    }
    
    [Fact]
    public async Task DeleteCategoryWithoutArticle()
    {
        var db = this.AppDbContext();
        var cat = this.Cat();
        db.Categories.Add(cat);
        await db.SaveChangesAsync();
        var service = new CategoryService(db);
        Assert.True(await service.DeleteCategory(cat.Id));
    }
    public AppDbContext AppDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return  new AppDbContext(options);
    }

    public Category Cat()
    {
        return new Category
        {
            Name = "Mathieu",
        };
    }
}