using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using site.Data;
using site.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddScoped<IHeureService, HeureService>();
builder.Services.AddScoped<CategoryService, CategoryService>();
builder.Services.AddScoped<ArticleService, ArticleService>();
builder.Services.AddScoped<RegisterService, RegisterService>();
var app = builder.Build();



app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();