using Microsoft.AspNetCore.Mvc;
using SecureIncidentReportingSystem.Models.ViewModels;

namespace SecureIncidentReportingSystem.Controllers
{
    // TEMPORARY: dummy data with the real shape. Backend replaces _users with a UserManager query.
    public class AdminController : Controller
    {
        private static readonly List<AdminUserViewModel> _users = new()
        {
            new() { Id = "u1", FirstName = "Neo", LastName = "Mabeba", UserName = "nmabeba",
                    Email = "neo@example.com", Role = "Manager", IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-30) },
            new() { Id = "u2", FirstName = "Dineo", LastName = "Feliti", UserName = "dfeliti",
                    Email = "dineo@example.com", Role = "SecurityAnalyst", IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-20) },
            new() { Id = "u3", FirstName = "Test", LastName = "Employee", UserName = "temp",
                    Email = "emp@example.com", Role = "Employee", IsActive = false,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-5) }
        };

        public IActionResult Index() => View(_users);

        public IActionResult Details(string id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();
            return View(user);
        }
    }
}