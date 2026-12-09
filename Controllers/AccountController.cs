using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Services;
using SecureIncidentReportingSystem.Models.ViewModels;
using System.Net;

namespace SecureIncidentReportingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _users;
        private readonly RoleManager<IdentityRole> _roles;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> users,
            RoleManager<IdentityRole> roles,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            ILogger<AccountController> logger)
        {
            _users = users;
            _roles = roles;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _logger = logger;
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
            if (!ModelState.IsValid)
                return View(model);

            var user = await _users.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            if (!user.EmailConfirmed)
            {
                ModelState.AddModelError(string.Empty, "Please verify your email address before logging in.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Your account is awaiting administrator approval or has been disabled.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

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
            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                EmailConfirmed = false,
                IsActive = false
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

            try
            {
                var token = await _users.GenerateEmailConfirmationTokenAsync(user);

                var confirmationUrl = Url.Action(
                    nameof(ConfirmEmail),
                    "Account",
                    new { userId = user.Id, token },
                    Request.Scheme);

                if (string.IsNullOrWhiteSpace(confirmationUrl))
                    throw new InvalidOperationException("Could not generate the email confirmation URL.");

                var safeName = WebUtility.HtmlEncode(user.FirstName);
                var safeUrl = WebUtility.HtmlEncode(confirmationUrl);

                var emailBody = $@"
                    <h2>Verify your email address</h2>
                    <p>Hello {safeName},</p>
                    <p>Thank you for registering with the Secure Incident Reporting System.</p>
                    <p>Please click the link below to verify your email:</p>
                    <p><a href=""{safeUrl}"">Verify my email address</a></p>
                    <p>After verification, your account will be submitted for administrator approval.</p>
                    <p>If you did not create this account, you can ignore this email.</p>";

                await _emailSender.SendAsync(user.Email!, "Verify your email address", emailBody);

                TempData["SuccessMessage"] =
                    "Registration successful. Please check your email and click the verification link. " +
                    "Your account will then require administrator approval.";

                return RedirectToAction(nameof(RegistrationConfirmation));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send verification email to {Email}", user.Email);

                TempData["ErrorMessage"] =
                    "Your account was created, but the verification email could not be sent. " +
                    "Please contact the administrator.";

                return RedirectToAction(nameof(RegistrationConfirmation));
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult RegistrationConfirmation() => View();

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail(string? userId, string? token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return View("ConfirmEmail", false);

            var user = await _users.FindByIdAsync(userId);

            if (user == null)
                return View("ConfirmEmail", false);

            if (user.EmailConfirmed)
                return View("ConfirmEmail", true);

            var result = await _users.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
            {
                _logger.LogWarning("Email confirmation failed for user {UserId}", userId);
                return View("ConfirmEmail", false);
            }

            return View("ConfirmEmail", true);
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
            if (!ModelState.IsValid)
                return View(model);

            var user = await _users.FindByEmailAsync(model.Email);

            if (user != null && user.IsActive && user.EmailConfirmed)
            {
                var token = await _users.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Action(
                    nameof(ResetPassword),
                    "Account",
                    new { token, email = user.Email },
                    Request.Scheme)!;

                await _emailSender.SendAsync(
                    user.Email!,
                    "Reset your password",
                    $"<p>We received a request to reset your password.</p>" +
                    $"<p><a href=\"{WebUtility.HtmlEncode(callbackUrl)}\">Reset password</a></p>" +
                    "<p>If you did not request this, ignore this email.</p>");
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

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _users.FindByEmailAsync(model.Email);

            if (user == null || !user.IsActive || !user.EmailConfirmed)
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
            if (User.IsInRole("Manager"))
                return RedirectToAction("Dashboard", "Manager");

            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Admin");

            if (User.IsInRole("Analyst"))
                return RedirectToAction("Dashboard", "Analyst");

            return RedirectToAction("Dashboard", "Reporter");
        }
    }
}
