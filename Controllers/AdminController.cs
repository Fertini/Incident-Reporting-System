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
            var users = await _users.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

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
                    IsActive = user.IsActive,
                    EmailConfirmed = user.EmailConfirmed
                });
            }

            ViewBag.AvailableRoles =
                new[] { "Admin", "Manager", "Analyst", "Reporter" };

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

            if (user == null)
                return NotFound();

            var currentRoles = await _users.GetRolesAsync(user);

            if (currentRoles.Count > 0)
            {
                var removeResult = await _users.RemoveFromRolesAsync(user, currentRoles);

                if (!removeResult.Succeeded)
                {
                    TempData["Error"] = string.Join(" ",
                        removeResult.Errors.Select(e => e.Description));

                    return RedirectToAction(nameof(Index));
                }
            }

            var result = await _users.AddToRoleAsync(user, role);

            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" ",
                    result.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(Index));
            }

            await _users.UpdateSecurityStampAsync(user);

            TempData["SuccessMessage"] = "User role updated.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveAccount(string userId)
        {
            var user = await _users.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            if (!user.EmailConfirmed)
            {
                TempData["Error"] =
                    "This account cannot be approved because its email address has not been verified.";

                return RedirectToAction(nameof(Index));
            }

            if (!user.IsActive)
            {
                user.IsActive = true;

                var result = await _users.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    TempData["Error"] = string.Join(" ",
                        result.Errors.Select(e => e.Description));

                    return RedirectToAction(nameof(Index));
                }

                await _users.UpdateSecurityStampAsync(user);
            }

            TempData["SuccessMessage"] = "User account approved and enabled.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DisableAccount(string userId)
        {
            var user = await _users.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            if (user.IsActive)
            {
                user.IsActive = false;

                var result = await _users.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    TempData["Error"] = string.Join(" ",
                        result.Errors.Select(e => e.Description));

                    return RedirectToAction(nameof(Index));
                }

                await _users.UpdateSecurityStampAsync(user);
            }

            TempData["SuccessMessage"] = "User account disabled.";
            return RedirectToAction(nameof(Index));
        }
    }
}
