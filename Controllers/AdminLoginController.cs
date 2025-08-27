using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Work_Avenue.Data;
using Work_Avenue.Models;
using Work_Avenue.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace Work_Avenue.Controllers
{
    public class AdminLoginController : Controller
    {
        private readonly WADbContext _context;

        public AdminLoginController(WADbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Find admin by email
                var admin = await _context.Admin
                    .FirstOrDefaultAsync(a => a.Email == model.Email);

                // Verify password (in production, use proper password hashing)
                if (admin != null && admin.Password == model.Password)
                {
                    // Create claims for the admin user
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, $"{admin.FirstName} {admin.LastName}"),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim("AdminId", admin.Id.ToString()),
                new Claim(ClaimTypes.Role, "Admin") // Add admin role claim
            };
                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe
                    };

                    // Sign in the admin user
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    // Redirect to admin dashboard or appropriate admin page
                    return RedirectToAction("Dashboard", "WorkAvenueAdmin");
                }

                // Add error message to TempData for the alert
                TempData["ErrorMessage"] = "Invalid email or password. Please try again.";
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            // Sign out the admin user
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to admin login page
            return RedirectToAction("Login", "AdminLogin");
        }
    }
}