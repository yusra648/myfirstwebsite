using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using myfirstproject.Database;
using myfirstproject.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add EmailSettings from configuration
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<EmailHelper>();

// Add EF Core
builder.Services.AddDbContext<sqlcontext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("con"));
});

// Add session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Middleware pipeline
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=My}/{action=Home}/{id?}");

app.Run();
