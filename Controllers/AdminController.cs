using Microsoft.AspNetCore.Mvc;
using SecureIncidentReportingSystem.Models;

namespace SecureIncidentReportingSystem.Controllers
{
    // TEMPORARY: dummy data so the views can be built. Backend replaces this.
    public class AdminController : Controller
    {
        private static readonly List<AdminUserViewModel> _users = new()
        {
            new() { UserId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    FullName = "Neo Mabeba", Username = "nmabeba", Email = "neo@example.com",
                    Role = "Manager", IsActive = true, CreatedAt = DateTime.Now.AddDays(-30) },
            new() { UserId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    FullName = "Dineo Feliti", Username = "dfeliti", Email = "dineo@example.com",
                    Role = "SecurityAnalyst", IsActive = true, CreatedAt = DateTime.Now.AddDays(-20) },
            new() { UserId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    FullName = "Test Employee", Username = "temp", Email = "emp@example.com",
                    Role = "Employee", IsActive = false, CreatedAt = DateTime.Now.AddDays(-5) }
        };

        public IActionResult Index() => View(_users);

        public IActionResult Details(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.UserId == id);
            if (user == null) return NotFound();
            return View(user);
        }
    }
}