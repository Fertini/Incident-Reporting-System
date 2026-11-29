using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Models.ViewModels;

namespace SecureIncidentReportingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _users;

        public AdminController(UserManager<ApplicationUser> users)
        {
            _users = users;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _users.Users.OrderBy(u => u.Email).ToListAsync();
            var models = new List<RoleAssignmentViewModel>();

            foreach (var user in users)
            {
                var roles = await _users.GetRolesAsync(user);
                models.Add(new RoleAssignmentViewModel
                {
                    UserId = user.Id,
                    Name = $"{user.FirstName} {user.LastName}".Trim(),
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? "Reporter",
                    Roles = roles.ToList(),
                    IsActive = user.IsActive
                });
            }

            ViewBag.AvailableRoles = new[] { "Admin", "Manager", "Analyst", "Reporter" };
            return View(models);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(string userId, string role)
        {
            var allowedRoles = new[] { "Admin", "Manager", "Analyst", "Reporter" };
            if (!allowedRoles.Contains(role))
                return BadRequest("Invalid role.");

            var user = await _users.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentRoles = await _users.GetRolesAsync(user);
            if (currentRoles.Count > 0)
                await _users.RemoveFromRolesAsync(user, currentRoles);

            var result = await _users.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "User role updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(string userId, bool isActive)
        {
            var user = await _users.FindByIdAsync(userId);
            if (user == null) return NotFound();

            user.IsActive = isActive;
            await _users.UpdateAsync(user);
            await _users.UpdateSecurityStampAsync(user);

            TempData["SuccessMessage"] = isActive ? "User account enabled." : "User account disabled.";
            return RedirectToAction(nameof(Index));
        }
    }
}
