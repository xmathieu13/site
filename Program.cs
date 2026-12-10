using Microsoft.EntityFrameworkCore;
using site.Data;
using site.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IHeureService, HeureService>();
builder.Services.AddScoped<CategoryService, CategoryService>();
builder.Services.AddScoped<ArticleService, ArticleService>();
var app = builder.Build();


app.UseStaticFiles();
app.MapRazorPages();
app.Run();