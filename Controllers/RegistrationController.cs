using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Work_Avenue.Data;
using Work_Avenue.Models;

namespace Work_Avenue.Controllers
{
    [Authorize] // This ensures all actions require authentication
    public class RegistrationController : Controller
    {
        private readonly WADbContext _context;

        public RegistrationController(WADbContext context)
        {
            _context = context;
        }

        // GET: Registration
        public async Task<IActionResult> Index()
        {
            return View(await _context.Registration.ToListAsync());
        }

        // GET: Registration/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Registration = await _context.Registration
                .FirstOrDefaultAsync(m => m.Id == id);
            if (Registration == null)
            {
                return NotFound();
            }

            return View(Registration);
        }

        // GET: Registration/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Registration/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Barangay,Municipality,Province,Email,Password,ConfirmPassword,PhoneNumber")] Registration Registration)
        {
            // Check if email already exists
            var emailExists = await _context.Registration.AnyAsync(u => u.Email == Registration.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "Email is already in use.");
                return View(Registration);
            }

            if (ModelState.IsValid)
            {
                _context.Add(Registration);
                await _context.SaveChangesAsync();

                // Add success message to TempData
                TempData["SuccessMessage"] = "Registration successful! You can now log in with your credentials.";

                return RedirectToAction("Login", "WorkAvenue");
            }
            return View(Registration);
        }

        // GET: Registration/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var registration = await _context.Registration.FindAsync(id);
            if (registration == null)
            {
                return NotFound();
            }
            // Clear the password for security - don't show it in the form
            registration.Password = "";
            registration.ConfirmPassword = "";
            return View(registration);
        }

        // POST: Registration/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Registration registration)
        {
            if (id != registration.Id)
            {
                return NotFound();
            }

            // Handle password validation logic for editing
            bool isPasswordChangeRequested = !string.IsNullOrEmpty(registration.Password) || !string.IsNullOrEmpty(registration.ConfirmPassword);

            if (!isPasswordChangeRequested)
            {
                // No password change - remove password validation
                ModelState.Remove("Password");
                ModelState.Remove("ConfirmPassword");
            }
            else
            {
                // Password change requested - validate both fields
                if (string.IsNullOrEmpty(registration.Password))
                {
                    ModelState.AddModelError("Password", "Password is required when changing password.");
                }
                else if (registration.Password.Length < 6)
                {
                    ModelState.AddModelError("Password", "Password must be at least 6 characters long.");
                }

                if (string.IsNullOrEmpty(registration.ConfirmPassword))
                {
                    ModelState.AddModelError("ConfirmPassword", "Please confirm your new password.");
                }
                else if (registration.Password != registration.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "The password and confirmation password do not match.");
                }
            }

            // Remove ConfirmPassword from ModelState after validation since it's not mapped to database
            ModelState.Remove("ConfirmPassword");

            if (ModelState.IsValid) // FIXED: Changed from !ModelState.IsValid
            {
                try
                {
                    // Get the existing entity from the database
                    var existingEntity = await _context.Registration.FindAsync(id);
                    if (existingEntity == null)
                    {
                        return NotFound();
                    }

                    // Update the basic fields
                    existingEntity.FirstName = registration.FirstName;
                    existingEntity.LastName = registration.LastName;
                    existingEntity.Barangay = registration.Barangay;
                    existingEntity.Municipality = registration.Municipality;
                    existingEntity.Province = registration.Province;
                    existingEntity.Email = registration.Email;
                    existingEntity.PhoneNumber = registration.PhoneNumber;

                    // Only update password if a new one was provided and validated
                    if (isPasswordChangeRequested && !string.IsNullOrEmpty(registration.Password))
                    {
                        existingEntity.Password = registration.Password; // TODO: Consider hashing this password
                                                                         // Set success message for password change
                        TempData["EditSuccessMessage"] = "✨ Your profile and password have been updated successfully!";
                    }
                    else
                    {
                        // Set success message for profile update only
                        TempData["EditSuccessMessage"] = "✨ Your profile has been updated successfully!";
                    }

                    // Set the DateEdited to the current time
                    existingEntity.DateEdited = DateTime.Now;
                    // DateRegistered is preserved automatically (don't change it)

                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "Applicant");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegistrationExists(registration.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // If validation failed, clear passwords for security and redisplay form
            registration.Password = "";
            registration.ConfirmPassword = "";
            return View(registration);
        }
        // GET: Registration/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Registration = await _context.Registration
                .FirstOrDefaultAsync(m => m.Id == id);
            if (Registration == null)
            {
                return NotFound();
            }

            return View(Registration);
        }

        // POST: Registration/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var Registration = await _context.Registration.FindAsync(id);
            if (Registration != null)
            {
                _context.Registration.Remove(Registration);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistrationExists(int id)
        {
            return _context.Registration.Any(e => e.Id == id);
        }
    }
}
