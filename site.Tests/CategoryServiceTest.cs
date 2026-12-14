using Microsoft.EntityFrameworkCore;
using site.Data;
using site.Services;

namespace site.Tests;

public class CategoryServiceTests
{
    [Fact]
    public async Task ExistingCategory_RenvoieTrue_QuandLeNomExiste()
    {
        // ARRANGE : la fausse base
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);

        var cat = new Category
        {
            Name = name
        };
		db.Categories.Add(cat);
		db.SaveChanges();

        var service = new CategoryService(db);
		
		var existingCategory = await service.ExistingCategory(cat.Name,null);
        // ACT
        // ??? 2 : appeler ExistingCategory("Sport", null) et garder le résultat dans une variable
		Assert.True(existingCategory != null);
        // ASSERT
        // ??? 3 : vérifier que le résultat est true
    }
}