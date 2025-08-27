using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Work_Avenue.Data;
using Work_Avenue.Models;

namespace Work_Avenue.Controllers
{
    [Authorize] // This ensures all actions require authentication
    public class Applicant : Controller
    {
        private readonly WADbContext _context;
        private readonly ILogger<Applicant> _logger;

        // This constructor will be used by DI
        [ActivatorUtilitiesConstructor]
        public Applicant(WADbContext context, ILogger<Applicant> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Alternative constructor for testing or other scenarios
        public Applicant(WADbContext context)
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

        public IActionResult Application()
        {
            return View();
        }

        // Profile action to show current user's details
        public async Task<IActionResult> Profile()
        {
            // Get the current user's email from the authentication context
            var currentUserEmail = User.Identity.Name;

            if (string.IsNullOrEmpty(currentUserEmail))
            {
                return RedirectToAction("Login", "WorkAvenue");
            }

            // If you store UserId in claims
            var userId = User.FindFirst("UserId")?.Value;
            var currentUser = await _context.Registration
                .FirstOrDefaultAsync(u => u.Id.ToString() == userId);

            if (currentUser == null)
            {
                return NotFound("User profile not found.");
            }

            return View(currentUser);
        }

        // GET: Registration/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registration
                .FirstOrDefaultAsync(m => m.Id == id);

            if (registration == null)
            {
                return NotFound();
            }

            return View(registration);
        }
    }
}