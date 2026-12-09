using Microsoft.EntityFrameworkCore;
using site.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();


app.UseStaticFiles();
app.MapRazorPages();
app.Run();