using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace site.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ContactMessage> Messages => Set<ContactMessage>();
    public DbSet<Article> Articles => Set<Article>();

    public DbSet<Category> Categories => Set<Category>();
}