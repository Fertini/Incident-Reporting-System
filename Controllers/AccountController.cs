using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Services;
using SecureIncidentReportingSystem.ViewModels;

namespace SecureIncidentReportingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly RoleManager<IdentityRole> _roles;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;

        public AccountController(UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender)
        {
            _users = users;
            _roles = roles;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToDashboard();

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _users.FindByEmailAsync(model.Email);
            if (user == null || !user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToDashboard();
            }

            if (result.IsLockedOut)
                ModelState.AddModelError(string.Empty, "This account is locked temporarily. Try again later.");
            else
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                EmailConfirmed = false,
                IsActive = true
            };

            var reporterRole = await _roles.FindByNameAsync("Reporter");
            if (reporterRole == null)
            {
                reporterRole = new IdentityRole
                {
                    Name = "Reporter",
                    NormalizedName = "REPORTER"
                };

                var roleResult = await _roles.CreateAsync(reporterRole);
                if (!roleResult.Succeeded)
            {
                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }
            }

            var result = await _users.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            var assignmentResult = await _users.AddToRoleAsync(user, "Reporter");
            if (!assignmentResult.Succeeded)
            {
                await _users.DeleteAsync(user);
                foreach (var error in assignmentResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["SuccessMessage"] = "Registration successful.";
            return RedirectToAction("Dashboard", "Reporter");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _users.FindByEmailAsync(model.Email);
            if (user != null && user.IsActive)
            {
                var token = await _users.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Action(nameof(ResetPassword), "Account", new { token, email = user.Email }, Request.Scheme)!;
                await _emailSender.SendAsync(user.Email!, "Reset your password",
                    $"<p>We received a request to reset your password.</p><p><a href=\"{callbackUrl}\">Reset password</a></p><p>If you did not request this, ignore this email.</p>");
            }

            TempData["PasswordResetSent"] = true;
            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation() => View();

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? token, string? email)
            {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(ForgotPassword));

            return View(new ResetPasswordViewModel { Token = token, Email = email });
        }

        // RESET PASSWORD - SAVE NEW PASSWORD

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _users.FindByEmailAsync(model.Email);
            if (user == null || !user.IsActive)
                return RedirectToAction(nameof(ResetPasswordConfirmation));

            var result = await _users.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
        }

            await _users.UpdateSecurityStampAsync(user);
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation() => View();

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied() => View();

        private IActionResult RedirectToDashboard()
        {
            if (User.IsInRole("Admin") || User.IsInRole("Manager"))
                return RedirectToAction("Dashboard", "Manager");
            if (User.IsInRole("Analyst"))
                return RedirectToAction("Search", "Incidents");
            return RedirectToAction("Dashboard", "Reporter");
        }
    }
}
