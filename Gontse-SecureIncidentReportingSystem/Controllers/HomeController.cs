
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;

namespace SecureIncidentReportingSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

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

                // Access to all incidents.
                break;

            default:

                return Forbid();
        }

        // Dashboard information
        ViewBag.UserRole = role;
        ViewBag.EmployeeName = User.Identity?.Name;

        ViewBag.TotalIncidents =
            await incidentsQuery.CountAsync();

        ViewBag.ReportedIncidents =
            await incidentsQuery.CountAsync(
                i => i.Status == "Reported");

        ViewBag.InvestigatingIncidents =
            await incidentsQuery.CountAsync(
                i => i.Status == "Under Investigation");

        ViewBag.ResolvedIncidents =
            await incidentsQuery.CountAsync(
                i => i.Status == "Resolved");

        // Incidents grouped by category
        ViewBag.IncidentsByCategory = await incidentsQuery
            .GroupBy(i => i.Category != null
                ? i.Category.CategoryName
                : "Uncategorised")
            .Select(g => new
            {
                Label = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(g => g.Count)
            .ToListAsync();

        // Incidents grouped by severity
        ViewBag.IncidentsBySeverity = await incidentsQuery
            .GroupBy(i => i.Severity)
            .Select(g => new
            {
                Label = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(g => g.Count)
            .ToListAsync();

        // Five most recent incidents
        ViewBag.RecentIncidents = await incidentsQuery
            .OrderByDescending(i => i.DateReported)
            .Take(5)
            .ToListAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
