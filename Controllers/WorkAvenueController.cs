using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Work_Avenue.Data;
using Work_Avenue.Models;
using Work_Avenue.ViewModels;

namespace Work_Avenue.Controllers
{
    public class WorkAvenueController : Controller
    {
        private readonly WADbContext _context;

        public WorkAvenueController(WADbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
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
                // Find user by email
                var user = await _context.Registration
                    .FirstOrDefaultAsync(u => u.Email == model.Email);

                // Verify password (in production, use proper password hashing)
                if (user != null && user.Password == model.Password)
                {
                    // Create claims for the user
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserId", user.Id.ToString())
            };
                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe
                    };

                    // Sign in the user
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    // Add success message for login
                    TempData["LoginSuccessMessage"] = $"Welcome, {user.FirstName}! You have successfully logged in.";

                    return RedirectToAction("Index", "Applicant");
                }

                // Add error message to TempData for the alert
                TempData["ErrorMessage"] = "Invalid email or password. Please try again.";
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Sign out the user
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Set logout success message
            TempData["LogoutSuccessMessage"] = "You have been successfully logged out. Thank you for visiting Work Avenue!";

            // Redirect to login page or home page
            return RedirectToAction("Index", "WorkAvenue");
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Forget()
        {
            return View();
        }
    }
}
