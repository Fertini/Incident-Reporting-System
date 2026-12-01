using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.ViewModels;
using SecureIncidentReportingSystem.TagHelpers;
using Microsoft.EntityFrameworkCore;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize(Roles = "Reporter")]
    public class ReporterController : MainAppController
    {
        private readonly UserManager<ApplicationUser> _users;

        public ReporterController(ApplicationDbContext context, UserManager<ApplicationUser> users) : base(context)
            => _users = users;

        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        public async Task<IActionResult> Dashboard()
        {
            var mine = _context.Incidents.AsNoTracking().Where(i => i.ReporterId == CurrentUserId);

            var vm = new ReporterViewModel
            {
                DisplayName = UserDisplay.Name(await _users.GetUserAsync(User)),
                ByStatus = await StatusCountsAsync(mine),
                ByCategory = await CategoryCountsAsync(mine),
                BySeverity = await SeverityCountsAsync(mine),
                Recent = await IncidentsWithDetails()
                    .Where(i => i.ReporterId == CurrentUserId)
                    .OrderByDescending(i => i.Id).Take(8).ToListAsync()
            };
            return View(vm);
        }



    }
}
