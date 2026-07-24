using Gestion_Bibliotheque.Data;
using Gestion_Bibliotheque.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(connStr))
    {
        options.UseSqlServer(connStr);
    }
    else
    {
        var dbPath = Path.Combine(builder.Environment.ContentRootPath, "bibliotheque.db");
        options.UseSqlite($"Data Source={dbPath}");
    }
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath        = "/Account/Login";
        options.LogoutPath       = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name      = "BiblioAuth";
        options.ExpireTimeSpan   = TimeSpan.FromHours(8);
    });

builder.Services.AddControllersWithViews(options =>
    options.Filters.Add<Gestion_Bibliotheque.Helpers.PendingRequestsFilter>());
builder.Services.AddScoped<Gestion_Bibliotheque.Helpers.PendingRequestsFilter>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Seed database on startup
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DbInitializer.SeedAsync(db);
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "Erreur lors de l'initialisation de la base de données.");
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
