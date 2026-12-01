using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.Enums;
using SecureIncidentReportingSystem.Models.ViewModels;
using SecureIncidentReportingSystem.TagHelpers;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : MainAppController
    {
        private readonly UserManager<ApplicationUser> _users;

        public ManagerController(ApplicationDbContext context, UserManager<ApplicationUser> users) : base(context)
            => _users = users;

        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        public async Task<IActionResult> Dashboard()
        {
            var all = _context.Incidents.AsNoTracking();

            var vm = new ManagerViewModel
            {
                DisplayName = UserDisplay.Name(await _users.GetUserAsync(User)),
                ByStatus = await StatusCountsAsync(all),
                ByCategory = await CategoryCountsAsync(all),
                BySeverity = await SeverityCountsAsync(all),
                Unassigned = await OnlyUnassigned(all).CountAsync(),
                CriticalOpen = await all.CountAsync(i => i.Severity == IncidentSeverity.Critical && !ClosedStatuses.Contains(i.Status)),
                Recent = await OnlyUnassigned(IncidentsWithDetails()) // showing recent unassigned incidents
                    .OrderByDescending(i => i.Id).Take(8).ToListAsync()
            };
            return View(vm);
        }
    }
}
