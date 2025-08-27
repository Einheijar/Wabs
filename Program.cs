using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Work_Avenue.Data;

var builder = WebApplication.CreateBuilder(args);

// Add this if you're using ILogger
builder.Services.AddLogging();

// Add database connection
builder.Services.AddDbContext<WADbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(options => {
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/WorkAvenue/Login";
    options.LogoutPath = "/WorkAvenue/Logout";
    options.AccessDeniedPath = "/Shared/Error";
    options.Cookie.HttpOnly = true;

    // Fix: Use different security policy for development vs production
    if (builder.Environment.IsDevelopment())
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Allows HTTP in development
    }
    else
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Requires HTTPS in production
    }

    options.Cookie.SameSite = SameSiteMode.Lax; // Changed from Strict to Lax for better compatibility
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Optional: Set session timeout
    options.SlidingExpiration = true; // Optional: Extend session on activity
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=WorkAvenue}/{action=Index}/{id?}");

app.Run();
