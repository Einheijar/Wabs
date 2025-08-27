using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Work_Avenue.Data;
using Work_Avenue.Models;
using Work_Avenue.ViewModels;

namespace Work_Avenue.Controllers
{
    [Authorize] // This ensures all actions require authentication
    public class AdminController : Controller
    {
        private readonly WADbContext _context;

        public AdminController(WADbContext context)
        {
            _context = context;
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            return View(await _context.Admin.ToListAsync());
        }

        // GET: Admin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Admin = await _context.Admin
                .FirstOrDefaultAsync(m => m.Id == id);
            if (Admin == null)
            {
                return NotFound();
            }

            return View(Admin);
        }

        // GET: Admin/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Email,Password,ConfirmPassword")] Admin Admin)
        {
            if (ModelState.IsValid)
            {
                _context.Add(Admin);
                await _context.SaveChangesAsync();
                return RedirectToAction("Dashboard", "WorkAvenueAdmin");
            }
            return View(Admin);
        }

        // GET: Admin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admin.FindAsync(id);
            if (admin == null)
            {
                return NotFound();
            }

            // Map to ViewModel
            var viewModel = new AdminEditViewModel
            {
                Id = admin.Id,
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                Email = admin.Email,
                DateRegistered = admin.DateRegistered,
                DateModified = admin.DateModified,
                Password = "", // Always empty for security
                ConfirmPassword = "" // Always empty for security
            };

            return View(viewModel);
        }

        // POST: Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminEditViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            // Get the existing entity from database
            var existingAdmin = await _context.Admin.FindAsync(id);
            if (existingAdmin == null)
            {
                return NotFound();
            }

            // Handle password validation
            bool passwordsEmpty = string.IsNullOrEmpty(viewModel.Password) && string.IsNullOrEmpty(viewModel.ConfirmPassword);
            bool passwordsProvided = !string.IsNullOrEmpty(viewModel.Password) && !string.IsNullOrEmpty(viewModel.ConfirmPassword);

            // Custom password validation
            if (!passwordsEmpty)
            {
                // If user is trying to change password, validate it
                if (string.IsNullOrEmpty(viewModel.Password))
                {
                    ModelState.AddModelError("Password", "Password is required when changing password.");
                }
                else if (viewModel.Password.Length < 6)
                {
                    ModelState.AddModelError("Password", "Password must be at least 6 characters long.");
                }

                if (string.IsNullOrEmpty(viewModel.ConfirmPassword))
                {
                    ModelState.AddModelError("ConfirmPassword", "Please confirm your password.");
                }
                else if (viewModel.Password != viewModel.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update the existing admin with new values
                    existingAdmin.FirstName = viewModel.FirstName;
                    existingAdmin.LastName = viewModel.LastName;
                    existingAdmin.Email = viewModel.Email;
                    existingAdmin.DateModified = DateTime.Now;

                    // Only update password if new one was provided
                    if (passwordsProvided)
                    {
                        existingAdmin.Password = viewModel.Password; // In real app, hash this password
                    }

                    _context.Update(existingAdmin);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Dashboard", "WorkAvenueAdmin");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminExists(viewModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // If validation failed, clear password fields for security before redisplaying
            viewModel.Password = "";
            viewModel.ConfirmPassword = "";

            return View(viewModel);
        }

        // GET: Admin/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Admin = await _context.Admin
                .FirstOrDefaultAsync(m => m.Id == id);
            if (Admin == null)
            {
                return NotFound();
            }

            return View(Admin);
        }

        // POST: Admin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var Admin = await _context.Admin.FindAsync(id);
            if (Admin != null)
            {
                _context.Admin.Remove(Admin);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminExists(int id)
        {
            return _context.Admin.Any(e => e.Id == id);
        }
    }
}
