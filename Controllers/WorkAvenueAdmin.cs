using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Work_Avenue.Data;
using Work_Avenue.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace Work_Avenue.Controllers
{
    public class BaseAdminController : Controller
    {
        protected string GetCurrentUserName()
        {
            return User.Identity?.Name ?? "Admin User";
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewBag.CurrentUserName = GetCurrentUserName();
            base.OnActionExecuting(context);
        }
    }

    [Authorize]
    public class WorkAvenueAdmin : BaseAdminController
    {
        private readonly WADbContext _context;
        private readonly ILogger<WorkAvenueAdmin> _logger;

        // This constructor will be used by DI
        [ActivatorUtilitiesConstructor]
        public WorkAvenueAdmin(WADbContext context, ILogger<WorkAvenueAdmin> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Alternative constructor for testing or other scenarios
        public WorkAvenueAdmin(WADbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            // Get counts for each position
            var registeredApplicantsCount = await _context.Registration.CountAsync();
            var registeredAdminCount = await _context.Admin.CountAsync();
            var csrCount = await _context.Application.CountAsync(a => a.JobPosition == "CSR");
            var kasambahayCount = await _context.Application.CountAsync(a => a.JobPosition == "Kasambahay");
            var backOfficeCount = await _context.Application.CountAsync(a => a.JobPosition == "Back Office");
            var dataAnalystCount = await _context.Application.CountAsync(a => a.JobPosition == "Data Analyst");
            var dataEncoderCount = await _context.Application.CountAsync(a => a.JobPosition == "Data Encoder");
            var dataEntryCount = await _context.Application.CountAsync(a => a.JobPosition == "Data Entry");
            var officeStaffCount = await _context.Application.CountAsync(a => a.JobPosition == "Office Staff");

            // Pass counts to ViewBag
            ViewBag.RegisteredApplicantsCount = registeredApplicantsCount;
            ViewBag.RegisteredAdminCount = registeredAdminCount;
            ViewBag.CsrCount = csrCount;
            ViewBag.KasambahayCount = kasambahayCount;
            ViewBag.BackOfficeCount = backOfficeCount;
            ViewBag.DataAnalystCount = dataAnalystCount;
            ViewBag.DataEncoderCount = dataEncoderCount;
            ViewBag.DataEntryCount = dataEntryCount;
            ViewBag.OfficeStaffCount = officeStaffCount;

            return View();
        }

        [HttpGet]
        public IActionResult ExportData(string type)
        {
            ViewBag.ExportType = type;
            ViewBag.TypeDisplayName = GetDisplayName(type);
            return PartialView("_ExportModal");
        }

        [HttpPost]
        public async Task<IActionResult> ExportToExcel(string type, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                // Add logging to help debug
                Console.WriteLine($"Export request: type={type}, startDate={startDate}, endDate={endDate}");

                byte[] fileContents;
                string fileName;
                string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                switch (type.ToLower())
                {
                    case "registeredapplicants":
                        var registrations = await GetFilteredRegistrations(startDate, endDate);
                        fileContents = GenerateRegistrationExcel(registrations);
                        fileName = $"RegisteredApplicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "registeredadmin":
                        var admins = await GetFilteredAdmins(startDate, endDate);
                        fileContents = GenerateAdminExcel(admins);
                        fileName = $"RegisteredAdmins_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "csr":
                        var csrApplicants = await GetFilteredApplications("CSR", startDate, endDate);
                        fileContents = GenerateApplicationExcel(csrApplicants, "CSR");
                        fileName = $"CSR_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "kasambahay":
                        var kasambahayApplicants = await GetFilteredApplications("Kasambahay", startDate, endDate);
                        fileContents = GenerateApplicationExcel(kasambahayApplicants, "Kasambahay");
                        fileName = $"Kasambahay_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "backoffice":
                        var backOfficeApplicants = await GetFilteredApplications("Back Office", startDate, endDate);
                        fileContents = GenerateApplicationExcel(backOfficeApplicants, "Back Office");
                        fileName = $"BackOffice_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "dataanalyst":
                        var dataAnalystApplicants = await GetFilteredApplications("Data Analyst", startDate, endDate);
                        fileContents = GenerateApplicationExcel(dataAnalystApplicants, "Data Analyst");
                        fileName = $"DataAnalyst_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "dataencoder":
                        var dataEncoderApplicants = await GetFilteredApplications("Data Encoder", startDate, endDate);
                        fileContents = GenerateApplicationExcel(dataEncoderApplicants, "Data Encoder");
                        fileName = $"DataEncoder_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "dataentry":
                        var dataEntryApplicants = await GetFilteredApplications("Data Entry", startDate, endDate);
                        fileContents = GenerateApplicationExcel(dataEntryApplicants, "Data Entry");
                        fileName = $"DataEntry_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    case "officestaff":
                        var officeStaffApplicants = await GetFilteredApplications("Office Staff", startDate, endDate);
                        fileContents = GenerateApplicationExcel(officeStaffApplicants, "Office Staff");
                        fileName = $"OfficeStaff_Applicants_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        break;

                    default:
                        return BadRequest("Invalid export type");
                }

                // Ensure we have content to return
                if (fileContents == null || fileContents.Length == 0)
                {
                    return BadRequest("No data available for export");
                }

                // Add proper headers for download
                Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                return File(fileContents, contentType, fileName);
            }
            catch (Exception ex)
            {
                // Log the detailed error
                Console.WriteLine($"Export error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                // Return a proper error response
                return StatusCode(500, $"Error generating export: {ex.Message}");
            }
        }

        // Helper methods remain the same but with added null checks
        private async Task<List<Registration>> GetFilteredRegistrations(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var query = _context.Registration.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(r => r.DateRegistered >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(r => r.DateRegistered <= endDate.Value.AddDays(1).AddTicks(-1));

                return await query.OrderBy(r => r.DateRegistered).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetFilteredRegistrations: {ex.Message}");
                throw;
            }
        }

        private async Task<List<Admin>> GetFilteredAdmins(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var query = _context.Admin.AsQueryable();

                if (startDate.HasValue)
                    query = query.Where(a => a.DateRegistered >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(a => a.DateRegistered <= endDate.Value.AddDays(1).AddTicks(-1));

                return await query.OrderBy(a => a.DateRegistered).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetFilteredAdmins: {ex.Message}");
                throw;
            }
        }

        private async Task<List<Application>> GetFilteredApplications(string jobPosition, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var query = _context.Application.Where(a => a.JobPosition == jobPosition);

                if (startDate.HasValue)
                    query = query.Where(a => a.DateRegistered >= startDate.Value);

                if (endDate.HasValue)
                    query = query.Where(a => a.DateRegistered <= endDate.Value.AddDays(1).AddTicks(-1));

                return await query.OrderBy(a => a.DateRegistered).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetFilteredApplications: {ex.Message}");
                throw;
            }
        }

        // Enhanced Excel generation with better error handling
        private byte[] GenerateRegistrationExcel(List<Registration> registrations)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Registered Applicants");

                // Headers
                worksheet.Cells[1, 1].Value = "First Name";
                worksheet.Cells[1, 2].Value = "Last Name";
                worksheet.Cells[1, 3].Value = "Barangay";
                worksheet.Cells[1, 4].Value = "Municipality";
                worksheet.Cells[1, 5].Value = "Province";
                worksheet.Cells[1, 6].Value = "Email";
                worksheet.Cells[1, 7].Value = "Phone Number";
                worksheet.Cells[1, 8].Value = "Date Registered";
                worksheet.Cells[1, 9].Value = "Date Edited";

                // Style headers
                using var headerRange = worksheet.Cells[1, 1, 1, 9];
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                // Data
                if (registrations != null && registrations.Count > 0)
                {
                    for (int i = 0; i < registrations.Count; i++)
                    {
                        var reg = registrations[i];
                        var row = i + 2;

                        worksheet.Cells[row, 1].Value = reg.FirstName ?? "";
                        worksheet.Cells[row, 2].Value = reg.LastName ?? "";
                        worksheet.Cells[row, 3].Value = reg.Barangay ?? "";
                        worksheet.Cells[row, 4].Value = reg.Municipality ?? "";
                        worksheet.Cells[row, 5].Value = reg.Province ?? "";
                        worksheet.Cells[row, 6].Value = reg.Email ?? "";
                        worksheet.Cells[row, 7].Value = reg.PhoneNumber ?? "";
                        worksheet.Cells[row, 8].Value = reg.DateRegistered.ToString("yyyy-MM-dd HH:mm:ss");
                        worksheet.Cells[row, 9].Value = reg.DateEdited?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    }
                }

                worksheet.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GenerateRegistrationExcel: {ex.Message}");
                throw new Exception("Failed to generate Excel file", ex);
            }
        }

        private byte[] GenerateAdminExcel(List<Admin> admins)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Registered Admins");

                // Headers
                worksheet.Cells[1, 1].Value = "First Name";
                worksheet.Cells[1, 2].Value = "Last Name";
                worksheet.Cells[1, 3].Value = "Email";
                worksheet.Cells[1, 4].Value = "Date Registered";
                worksheet.Cells[1, 5].Value = "Date Modified";

                // Style headers
                using var headerRange = worksheet.Cells[1, 1, 1, 5];
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                // Data
                if (admins != null && admins.Count > 0)
                {
                    for (int i = 0; i < admins.Count; i++)
                    {
                        var admin = admins[i];
                        var row = i + 2;

                        worksheet.Cells[row, 1].Value = admin.FirstName ?? "";
                        worksheet.Cells[row, 2].Value = admin.LastName ?? "";
                        worksheet.Cells[row, 3].Value = admin.Email ?? "";
                        worksheet.Cells[row, 4].Value = admin.DateRegistered.ToString("yyyy-MM-dd HH:mm:ss");
                        worksheet.Cells[row, 5].Value = admin.DateModified?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    }
                }

                worksheet.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GenerateAdminExcel: {ex.Message}");
                throw new Exception("Failed to generate Admin Excel file", ex);
            }
        }

        private byte[] GenerateApplicationExcel(List<Application> applications, string jobPosition)
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add($"{jobPosition} Applicants");

                // Headers
                worksheet.Cells[1, 1].Value = "First Name";
                worksheet.Cells[1, 2].Value = "Last Name";
                worksheet.Cells[1, 3].Value = "Email Address";
                worksheet.Cells[1, 4].Value = "Contact Number";
                worksheet.Cells[1, 5].Value = "Age";
                worksheet.Cells[1, 6].Value = "Job Position";
                worksheet.Cells[1, 7].Value = "Job Location";
                worksheet.Cells[1, 8].Value = "Preferred Interview Date";
                worksheet.Cells[1, 9].Value = "Preferred Interview Time";
                worksheet.Cells[1, 10].Value = "Cover Letter";
                worksheet.Cells[1, 11].Value = "Resume Path";
                worksheet.Cells[1, 12].Value = "Additional Documents Path";
                worksheet.Cells[1, 13].Value = "Date Applied";

                // Style headers
                using var headerRange = worksheet.Cells[1, 1, 1, 13];
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                // Data
                if (applications != null && applications.Count > 0)
                {
                    for (int i = 0; i < applications.Count; i++)
                    {
                        var app = applications[i];
                        var row = i + 2;

                        worksheet.Cells[row, 1].Value = app.FirstName ?? "";
                        worksheet.Cells[row, 2].Value = app.LastName ?? "";
                        worksheet.Cells[row, 3].Value = app.EmailAddress ?? "";
                        worksheet.Cells[row, 4].Value = app.ContactNumber ?? "";
                        worksheet.Cells[row, 5].Value = app.Age;
                        worksheet.Cells[row, 6].Value = app.JobPosition ?? "";
                        worksheet.Cells[row, 7].Value = app.JobLocation ?? "";
                        worksheet.Cells[row, 8].Value = app.PreferredInterviewDate.ToString("yyyy-MM-dd");
                        worksheet.Cells[row, 9].Value = app.PreferredInterviewTime.ToString(@"hh\:mm");
                        worksheet.Cells[row, 10].Value = app.CoverLetter ?? "";
                        worksheet.Cells[row, 11].Value = app.ResumePath ?? "";
                        worksheet.Cells[row, 12].Value = app.AdditionalDocumentsPath ?? "";
                        worksheet.Cells[row, 13].Value = app.DateRegistered.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                }

                worksheet.Cells.AutoFitColumns();
                return package.GetAsByteArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GenerateApplicationExcel: {ex.Message}");
                throw new Exception("Failed to generate Application Excel file", ex);
            }
        }

        private string GetDisplayName(string type)
        {
            return type.ToLower() switch
            {
                "registeredapplicants" => "Registered Applicants",
                "registeredadmin" => "Registered Admin",
                "csr" => "CSR Applicants",
                "kasambahay" => "Kasambahay Applicants",
                "backoffice" => "Back Office Applicants",
                "dataanalyst" => "Data Analyst Applicants",
                "dataencoder" => "Data Encoder Applicants",
                "dataentry" => "Data Entry Applicants",
                "officestaff" => "Office Staff Applicants",
                _ => type
            };
        }

        // Profile action to show current admin user's details
        public async Task<IActionResult> Profile()
        {
            // Get the current user's email from the authentication context
            var currentUserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var adminId = User.FindFirst("AdminId")?.Value;

            if (string.IsNullOrEmpty(currentUserEmail) && string.IsNullOrEmpty(adminId))
            {
                return RedirectToAction("Login", "AdminLogin");
            }

            Admin currentAdmin = null;

            // Try to find by AdminId claim first (most reliable)
            if (!string.IsNullOrEmpty(adminId))
            {
                currentAdmin = await _context.Admin
                    .FirstOrDefaultAsync(a => a.Id.ToString() == adminId);
            }

            // Fallback to finding by email if AdminId lookup failed
            if (currentAdmin == null && !string.IsNullOrEmpty(currentUserEmail))
            {
                currentAdmin = await _context.Admin
                    .FirstOrDefaultAsync(a => a.Email == currentUserEmail);
            }

            if (currentAdmin == null)
            {
                // Add some debugging information
                var allClaims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                ViewBag.DebugInfo = $"Claims: {string.Join(", ", allClaims.Select(c => $"{c.Type}={c.Value}"))}";
                ViewBag.ErrorMessage = "Admin profile not found. Please contact support.";
                return View("ProfileNotFound");
            }

            return View(currentAdmin);
        }

        public async Task<IActionResult> RegisteredApplicants()
        {
            return View(await _context.Registration.ToListAsync());
        }

        public async Task<IActionResult> RegisteredAdmin()
        {
            return View(await _context.Admin.ToListAsync());
        }

        public async Task<IActionResult> CsrApplicants()
        {
            var csrApplicants = await _context.Application
                .Where(a => a.JobPosition == "CSR")
                .ToListAsync();
            return View(csrApplicants);
        }

        public async Task<IActionResult> KasambahayApplicants()
        {
            var kasambahayApplicants = await _context.Application
                .Where(a => a.JobPosition == "Kasambahay")
                .ToListAsync();
            return View(kasambahayApplicants);
        }

        public async Task<IActionResult> BackofficeApplicants()
        {
            var backofficeApplicants = await _context.Application
                .Where(a => a.JobPosition == "Back Office")
                .ToListAsync();
            return View(backofficeApplicants);
        }

        public async Task<IActionResult> DataAnalystApplicants()
        {
            var dataAnalystApplicants = await _context.Application
                .Where(a => a.JobPosition == "Data Analyst")
                .ToListAsync();
            return View(dataAnalystApplicants);
        }

        public async Task<IActionResult> DataEncoderApplicants()
        {
            var dataEncoderApplicants = await _context.Application
                .Where(a => a.JobPosition == "Data Encoder")
                .ToListAsync();
            return View(dataEncoderApplicants);
        }

        public async Task<IActionResult> DataEntryApplicants()
        {
            var dataEntryApplicants = await _context.Application
                .Where(a => a.JobPosition == "Data Entry")
                .ToListAsync();
            return View(dataEntryApplicants);
        }

        public async Task<IActionResult> OfficeStaffApplicants()
        {
            var officeStaffApplicants = await _context.Application
                .Where(a => a.JobPosition == "Office Staff")
                .ToListAsync();
            return View(officeStaffApplicants);
        }

        public IActionResult RegisterAdmin()
        {
            return View();
        }

        // GET: Admin/Details/5 (existing method for viewing specific admin details)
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
    }
}