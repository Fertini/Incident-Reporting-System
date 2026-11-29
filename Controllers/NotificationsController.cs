using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize]
    public class NotificationsController : MainAppController
    {
        public NotificationsController(ApplicationDbContext context) : base(context) { }

        public async Task<IActionResult> Notifications()
        {
            var notifications = await _context.Notifications.AsNoTracking()
                .Where(n => n.UserId == CurrentUserId)
                .OrderByDescending(n => n.CreatedAtUtc) 
                .ToListAsync();

            Log(CurrentUserId, "Viewed notifications");
            await _context.SaveChangesAsync();

            return View(notifications);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead() // marking all notifications as read
        {
            var unread = await _context.Notifications.Where(n => n.UserId == CurrentUserId && !n.IsRead).ToListAsync();

            var now = DateTime.UtcNow;

            foreach (var n in unread) { n.IsRead = true; n.ReadAtUtc = now; }
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Notifications));
        }
    }
}
