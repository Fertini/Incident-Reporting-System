using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.ViewModels;
using SecureIncidentReportingSystem.TagHelpers;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize(Roles = "Analyst")]
    public class AnalystController : MainAppController
    {
        private readonly UserManager<ApplicationUser> _users;

        public AnalystController(ApplicationDbContext context, UserManager<ApplicationUser> users) : base(context)
            => _users = users;

        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        public async Task<IActionResult> Dashboard()
        {
            // Incidents currently assigned to this analyst
            var mine = _context.Incidents.AsNoTracking().Where(i =>
                i.Assignments.Any(a => a.AnalystId == CurrentUserId && a.UnassignedAtUtc == null));

            var vm = new AnalystViewModel
            {
                DisplayName = UserDisplay.Name(await _users.GetUserAsync(User)),
                ByStatus = await StatusCountsAsync(mine),
                ByCategory = await CategoryCountsAsync(mine),
                BySeverity = await SeverityCountsAsync(mine),
                Recent = await IncidentsWithDetails()
                    .Where(i => i.Assignments.Any(a => a.AnalystId == CurrentUserId && a.UnassignedAtUtc == null))
                    .OrderByDescending(i => i.Id).Take(8).ToListAsync()
            };
            return View(vm);
        }
    }
}