
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.ViewModels;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize]
    public class IncidentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IncidentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display incidents according to the logged-in user's role
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employeeIdClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Forbid();
            }

            var role = User.FindFirstValue(ClaimTypes.Role);

            IQueryable<Incident> incidentsQuery = _context.Incidents
                .AsNoTracking();

            switch (role)
            {
                case "Employee":

                    incidentsQuery = incidentsQuery
                        .Where(i => i.ReportedByEmployeeId == employeeId);

                    break;

                case "Security Analyst":

                    incidentsQuery = incidentsQuery
                        .Where(i => _context.IncidentAssignments.Any(a =>
                            a.IncidentId == i.IncidentId &&
                            a.AssignedToEmployeeId == employeeId));

                    break;

                case "Manager":
                case "Administrator":

                    break;

                default:

                    return Forbid();
            }

            var incidents = await incidentsQuery
                .Include(i => i.Category)
                .OrderByDescending(i => i.DateReported)
                .ToListAsync();

            return View(incidents);
        }

        // Display incident details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var employeeIdClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Forbid();
            }

            var role = User.FindFirstValue(ClaimTypes.Role);

            IQueryable<Incident> incidentsQuery = _context.Incidents
                .AsNoTracking();

            switch (role)
            {
                case "Employee":

                    incidentsQuery = incidentsQuery
                        .Where(i => i.ReportedByEmployeeId == employeeId);

                    break;

                case "Security Analyst":

                    incidentsQuery = incidentsQuery
                        .Where(i => _context.IncidentAssignments.Any(a =>
                            a.IncidentId == i.IncidentId &&
                            a.AssignedToEmployeeId == employeeId));

                    break;

                case "Manager":
                case "Administrator":

                    break;

                default:

                    return Forbid();
            }

            var incident = await incidentsQuery
                .Include(i => i.Category)
                .Include(i => i.ReportedByEmployee)
                .FirstOrDefaultAsync(i => i.IncidentId == id);

            if (incident == null)
            {
                return NotFound();
            }

            var model = new IncidentDetailsViewModel
            {
                Incident = incident,

                Evidences = await _context.Evidences
                    .AsNoTracking()
                    .Include(e => e.UploadedByEmployee)
                    .Where(e => e.IncidentId == id)
                    .OrderByDescending(e => e.DateUploaded)
                    .ToListAsync(),

                Assignments = await _context.IncidentAssignments
                    .AsNoTracking()
                    .Include(a => a.AssignedEmployee)
                    .Include(a => a.AssigningEmployee)
                    .Where(a => a.IncidentId == id)
                    .OrderByDescending(a => a.AssignedDate)
                    .ToListAsync(),

                History = await _context.IncidentHistories
                    .AsNoTracking()
                    .Include(h => h.Employee)
                    .Where(h => h.IncidentId == id)
                    .OrderByDescending(h => h.DateChanged)
                    .ToListAsync()
            };

            return View(model);
        }

        // Display the incident reporting form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();

            return View(new CreateIncidentViewModel());
        }

        // Process a submitted incident
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateIncidentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(model);
            }

            var employeeIdClaim = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(employeeIdClaim, out int employeeId))
            {
                return Forbid();
            }

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == model.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Please select a valid category.");

                await LoadCategories();
                return View(model);
            }

            var incident = new Incident
            {
                Title = model.Title,
                Description = model.Description,
                CategoryId = model.CategoryId!.Value,
                Severity = model.Severity,
                Status = "Reported",
                ReportedByEmployeeId = employeeId,
                DateReported = DateTime.Now
            };

            _context.Incidents.Add(incident);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Your incident has been reported successfully.";

            return RedirectToAction("Index", "Incident");
        }

        // Load incident categories into the dropdown
        private async Task LoadCategories()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "CategoryName");
        }
    }
}
