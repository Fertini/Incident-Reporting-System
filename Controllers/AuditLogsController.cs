using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuditLogsController : MainAppController
    {
        public AuditLogsController(ApplicationDbContext context) : base(context) { }

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            const int pageSize = 25;
            if (page < 1) page = 1;

            var query = _context.AuditLogs.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(a => a.Action.Contains(search) || (a.Details != null && a.Details.Contains(search)));

            var total = await query.CountAsync();
            var logs = await query.OrderByDescending(a => a.CreatedAtUtc)
                                  .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var ids = logs.Select(l => l.UserId).Distinct().ToList();
            var names = await _context.Users.AsNoTracking().Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FirstName + " " + u.LastName);

            ViewBag.Names = names;
            ViewBag.Search = search;
            ViewBag.Page = page;
            ViewBag.HasNext = page * pageSize < total;
            return View(logs);
        }
    }
}