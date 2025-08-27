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
    public class ApplicationController : Controller
    {
        private readonly WADbContext _context;

        public ApplicationController(WADbContext context)
        {
            _context = context;
        }

        // GET: Application
        public async Task<IActionResult> Index()
        {
            return View(await _context.Application.ToListAsync());
        }

        // GET: Application/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Application = await _context.Application
                .FirstOrDefaultAsync(m => m.Id == id);
            if (Application == null)
            {
                return NotFound();
            }

            return View(Application);
        }

        // GET: Application/Create
        public async Task<IActionResult> Create()
        {
            var application = new Application();

            // Get the current user's ID from claims
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                // Fetch user registration data
                var userRegistration = await _context.Registration
                    .FirstOrDefaultAsync(r => r.Id == userId);

                if (userRegistration != null)
                {
                    // Pre-populate the application form with user data
                    application.FirstName = userRegistration.FirstName;
                    application.LastName = userRegistration.LastName;
                    application.EmailAddress = userRegistration.Email;
                    application.ContactNumber = userRegistration.PhoneNumber;
                }
            }

            return View(application);
        }

        // POST: Application/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,EmailAddress,ContactNumber,Age,JobPosition,JobLocation,PreferredInterviewDate,PreferredInterviewTime,CoverLetter,Resume,AdditionalDocuments")] Application Application)
        {

            // Validate interview time
            var validTimes = new List<TimeSpan>
    {
        new TimeSpan(8, 0, 0),  // 8:00 AM
        new TimeSpan(9, 0, 0),  // 9:00 AM
        new TimeSpan(10, 0, 0), // 10:00 AM
        new TimeSpan(11, 0, 0), // 11:00 AM
        new TimeSpan(13, 0, 0), // 1:00 PM
        new TimeSpan(14, 0, 0)  // 2:00 PM
    };

            if (!validTimes.Contains(Application.PreferredInterviewTime))
            {
                ModelState.AddModelError("PreferredInterviewTime", "Please select a valid interview time.");
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    // Handle resume file upload
                    if (Application.Resume != null)
                    {
                        string resumeFileName = await SaveFileAsync(Application.Resume, "resumes");
                        Application.ResumePath = resumeFileName;
                    }
                    else
                    {
                        // If Resume is required, add an error to ModelState
                        ModelState.AddModelError("Resume", "Resume file is required.");
                        return View(Application);
                    }

                    // Handle additional documents file upload
                    if (Application.AdditionalDocuments != null)
                    {
                        string additionalDocsFileName = await SaveFileAsync(Application.AdditionalDocuments, "documents");
                        Application.AdditionalDocumentsPath = additionalDocsFileName;
                    }

                    _context.Add(Application);
                    await _context.SaveChangesAsync();

                    TempData["ApplicationSuccessMessage"] = $"Your application for {Application.JobPosition} has been submitted successfully! We'll review it and get back to you soon.";

                    return RedirectToAction("Index", "Applicant");
                }
                catch (Exception ex)
                {
                    //ModelState.AddModelError("", "An error occurred while saving: " + ex.Message);
                    return View(Application);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(Application);
        }

        // Helper method to save files
        private async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            // Create directory if it doesn't exist
            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate unique filename
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return the relative path to store in database
            return Path.Combine(folderName, uniqueFileName);
        }

        // Method to download files
        public IActionResult Download(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return NotFound();
            }

            // Get the absolute path of the file
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath);

            // Check if file exists
            if (!System.IO.File.Exists(fullPath))
            {
                return NotFound();
            }

            // Get the file name from the path
            string fileName = Path.GetFileName(fullPath);

            // Determine content type based on file extension
            string contentType = GetContentType(Path.GetExtension(fullPath));

            // Return the file
            return PhysicalFile(fullPath, contentType, fileName);
        }

        // Helper method to determine content type
        private string GetContentType(string fileExtension)
        {
            switch (fileExtension.ToLower())
            {
                case ".pdf":
                    return "application/pdf";
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".zip":
                    return "application/zip";
                default:
                    return "application/octet-stream";
            }
        }

        // GET: Application/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Application = await _context.Application.FindAsync(id);
            if (Application == null)
            {
                return NotFound();
            }

            // Set the display properties instead of trying to set IFormFile properties
            if (!string.IsNullOrEmpty(Application.ResumePath))
            {
                Application.CurrentResumeName = Path.GetFileName(Application.ResumePath);
            }

            if (!string.IsNullOrEmpty(Application.AdditionalDocumentsPath))
            {
                Application.CurrentAdditionalDocumentsName = Path.GetFileName(Application.AdditionalDocumentsPath);
            }

            return View(Application);
        }

        // POST: Application/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,EmailAddress,ContactNumber,Age,JobPosition,JobLocation,PreferredInterviewDate,PreferredInterviewTime,CoverLetter,ResumePath,AdditionalDocumentsPath")] Application Application, IFormFile Resume, IFormFile AdditionalDocuments)
        {
            if (id != Application.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    var existingApplication = await _context.Application.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

                    // Preserve the original registration date
                    Application.DateRegistered = existingApplication.DateRegistered;

                    // Handle resume file upload
                    if (Resume != null)
                    {
                        string resumeFileName = await SaveFileAsync(Resume, "resumes");
                        Application.ResumePath = resumeFileName;
                    }
                    else
                    {
                        // Retain the existing resume path if no new file is uploaded
                        Application.ResumePath = existingApplication.ResumePath;
                    }

                    // Handle additional documents file upload
                    if (AdditionalDocuments != null)
                    {
                        string additionalDocsFileName = await SaveFileAsync(AdditionalDocuments, "documents");
                        Application.AdditionalDocumentsPath = additionalDocsFileName;
                    }
                    else
                    {
                        // Retain the existing additional documents path if no new file is uploaded
                        Application.AdditionalDocumentsPath = existingApplication.AdditionalDocumentsPath;
                    }

                    _context.Update(Application);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApplicationExists(Application.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(Application);
        }

        // GET: Application/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Application = await _context.Application
                .FirstOrDefaultAsync(m => m.Id == id);
            if (Application == null)
            {
                return NotFound();
            }

            return View(Application);
        }

        // POST: Application/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var Application = await _context.Application.FindAsync(id);
            if (Application != null)
            {
                _context.Application.Remove(Application);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ApplicationExists(int id)
        {
            return _context.Application.Any(e => e.Id == id);
        }
    }
}
