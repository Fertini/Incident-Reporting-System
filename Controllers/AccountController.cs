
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
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Employee> _passwordHasher;
        private readonly PasswordResetService _passwordResetService;
        private readonly ILogger<AccountController> _logger;
        private readonly IWebHostEnvironment _environment;

        public AccountController(
            ApplicationDbContext context,
            IPasswordHasher<Employee> passwordHasher,
            PasswordResetService passwordResetService,
            ILogger<AccountController> logger,
            IWebHostEnvironment environment)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _passwordResetService = passwordResetService;
            _logger = logger;
            _environment = environment;
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Email",
                    "This email address is already registered.");
                return View(model);
            }

            var employee = new Employee
            {
                FullName = model.FullName,
                Email = model.Email,
                Role = "Employee",
                IsActive = true,
                DateCreated = DateTime.Now
            };

            employee.PasswordHash =
                _passwordHasher.HashPassword(employee, model.Password);

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            await SignInEmployee(employee);

            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email);

            if (employee == null || !employee.IsActive ||
                string.IsNullOrEmpty(employee.PasswordHash))
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");
                return View(model);
            }

            var result = _passwordHasher.VerifyHashedPassword(
                employee, employee.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");
                return View(model);
            }

            await SignInEmployee(employee);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // FORGOT PASSWORD - DISPLAY PAGE

        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // FORGOT PASSWORD - GENERATE RESET LINK

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e =>
                    e.Email == model.Email && e.IsActive);

            if (employee != null && _environment.IsDevelopment())
            {
                string token = _passwordResetService.GenerateToken();

                // Store only the token hash in the database.
                employee.PasswordResetToken =
                    _passwordResetService.HashToken(token);

                // Token expires after 15 minutes.
                employee.PasswordResetTokenExpiry =
                    DateTime.UtcNow.AddMinutes(15);

                await _context.SaveChangesAsync();

                string resetLink = _passwordResetService.GenerateResetLink(
                    $"{Request.Scheme}://{Request.Host}",
                    employee.Email,
                    token);

                // Display the reset link in the development terminal.
                _logger.LogWarning(
                    "DEVELOPMENT PASSWORD RESET LINK: {ResetLink}",
                    resetLink);
            }

            // Do not reveal whether an email address is registered.
            return RedirectToAction("ForgotPasswordConfirmation");
        }

        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // RESET PASSWORD - DISPLAY PAGE

        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(
            string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                TempData["ResetError"] =
                    "The password reset link is invalid.";
                return RedirectToAction("ForgotPassword");
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email);

            if (employee == null ||
                string.IsNullOrEmpty(employee.PasswordResetToken) ||
                employee.PasswordResetTokenExpiry == null ||
                employee.PasswordResetTokenExpiry <= DateTime.UtcNow ||
                !_passwordResetService.TokenMatches(
                    token, employee.PasswordResetToken))
            {
                TempData["ResetError"] =
                    "The password reset link is invalid or has expired.";
                return RedirectToAction("ForgotPassword");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // RESET PASSWORD - SAVE NEW PASSWORD

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == model.Email);

            if (employee == null ||
                string.IsNullOrEmpty(employee.PasswordResetToken) ||
                employee.PasswordResetTokenExpiry == null ||
                employee.PasswordResetTokenExpiry <= DateTime.UtcNow ||
                !_passwordResetService.TokenMatches(
                    model.Token, employee.PasswordResetToken))
            {
                TempData["ResetError"] =
                    "The password reset link is invalid or has expired.";
                return RedirectToAction("ForgotPassword");
            }

            // Hash the new password using the existing password hasher.
            employee.PasswordHash =
                _passwordHasher.HashPassword(
                    employee, model.NewPassword);

            // Invalidate the reset token after successful use.
            employee.PasswordResetToken = null;
            employee.PasswordResetTokenExpiry = null;

            await _context.SaveChangesAsync();

            TempData["ResetSuccess"] =
                "Your password has been reset successfully. You can now log in.";

            return RedirectToAction("Login");
        }

        private async Task SignInEmployee(Employee employee)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    employee.EmployeeId.ToString()),
                new Claim(ClaimTypes.Name, employee.FullName),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, employee.Role)
            };

            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
