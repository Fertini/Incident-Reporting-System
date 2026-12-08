using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.Enums;
using SecureIncidentReportingSystem.Models.ViewModels;
using System.Security.Claims;

namespace SecureIncidentReportingSystem.Controllers
{
    public abstract class MainAppController : Controller
    {
        protected readonly ApplicationDbContext _context;

        protected MainAppController(ApplicationDbContext context) => _context = context;

        protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!; // current user logged in

        protected static readonly IncidentStatus[] ClosedStatuses = // statuses where incidents no longer require action
            { IncidentStatus.Resolved, IncidentStatus.Closed, IncidentStatus.Rejected };

        protected void Log(string userId, string action, string? entityName = null, string? entityId = null, string? details = null) // method to log activities
        {
            _context.AuditLogs.Add(new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        protected void Notify(string userId, string title, string message, NotificationType type, string? relatedEntityType = null, int? incidentId = null) // method to create notifications
        {
            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false,
                NotificationType = type.ToString(),
                RelatedEntityType = incidentId.HasValue ? "Incident" : null,
                RelatedEntityId = incidentId,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        // Incidents details that the table row needs to populate with.
        protected IQueryable<Incident> IncidentsWithDetails() => _context.Incidents.AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.Reporter)
            .Include(i =>i.Assignments).ThenInclude(a => a.Analyst);

        // Open incidents that are currently unassigned
        protected static IQueryable<Incident> OnlyUnassigned(IQueryable<Incident> q) =>
            q.Where(i => !i.Assignments
                .Any(a => a.UnassignedAtUtc == null) && !ClosedStatuses
                .Contains(i.Status));

        protected static async Task<Dictionary<string, int>> StatusCountsAsync(IQueryable<Incident> query)
        {
            var rows = await query.GroupBy(i => i.Status) // counting  incidents by their current status
                                    .Select(g => new { g.Key, Count = g.Count() })
                                    .ToListAsync();

            return rows.ToDictionary(r => r.Key.ToString(), r => r.Count, StringComparer.OrdinalIgnoreCase); 
        }

        protected static async Task<List<ChartPoint>> CategoryCountsAsync(IQueryable<Incident> query)
        {
            var rows = await query.GroupBy(i => i.Category.Name)
                .Select(g => new { g.Key, Count = g.Count() })
                .OrderByDescending(r => r.Count).ThenBy(r => r.Key)
                .ToListAsync();
            return rows.Select(r => new ChartPoint(r.Key, r.Count)).ToList();
        }

        // Incidents per severity in fixed Low → Critical order.
        protected static async Task<List<ChartPoint>> SeverityCountsAsync(IQueryable<Incident> query)
        {
            var rows = await query.GroupBy(i => i.Severity).Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
            return Enum.GetValues<IncidentSeverity>()
                .Select(s => new ChartPoint(s.ToString(), rows.FirstOrDefault(r => r.Key == s)?.Count ?? 0))
                .ToList();
        }
    }
}

