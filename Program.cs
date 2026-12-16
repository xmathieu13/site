using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using site.Data;
using site.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
/*
 * Authentification et solidite du mot de passe
 * 
 */
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Reglages:TimeBlocked"));
    options.Lockout.MaxFailedAccessAttempts = builder.Configuration.GetValue<int>("Reglages:MaxEchecs");
}).AddEntityFrameworkStores<AppDbContext>().AddErrorDescriber<FrenchIdentityErrorDescriber>();
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});
builder.Services.AddControllers();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.LogoutPath = "/Logout";
    options.AccessDeniedPath = "/Refused";
});
/*
 * Serivces ajoutés pour l'injection de dépendance
 */
builder.Services.AddScoped<IHeureService, HeureService>();
builder.Services.AddScoped<CategoryService, CategoryService>();
builder.Services.AddScoped<ArticleService, ArticleService>();
builder.Services.AddScoped<AccountService, AccountService>();
builder.Services.AddScoped<JwtService, JwtService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Vue", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetValue<string>("Reglages:Origin") ?? throw new InvalidOperationException()).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});
builder.Services.AddAuthentication().AddJwtBearer("Jwt", options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["BEARER"];
            return Task.CompletedTask;
        }
    };
});
var app = builder.Build();

/*
 * Création d'un utilisateur admin 
 */
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }
    var emailAdmin = builder.Configuration["Admin:Email"];
    if (!string.IsNullOrEmpty(emailAdmin))
    {
        var user= await userManager.FindByEmailAsync(emailAdmin);
        if (user != null && !await userManager.IsInRoleAsync(user,"Admin"))
        {
           await userManager.AddToRoleAsync(user,"Admin");
        }
    }
    
}
/*
 * Gestion des erreurs
 */
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Erreur/500");
}
app.UseCors("Vue");
app.UseStatusCodePagesWithReExecute("/Erreur/{0}");

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();


app.Run();