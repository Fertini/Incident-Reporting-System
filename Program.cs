
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecureIncidentReportingSystem.Data;
using SecureIncidentReportingSystem.Models;
using SecureIncidentReportingSystem.Services;

namespace SecureIncidentReportingSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is missing.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

// Password reset service
builder.Services.AddScoped<PasswordResetService>();

// Cookie authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
    });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.SlidingExpiration = true;
            });

            builder.Services.AddScoped<
                SecureIncidentReportingSystem.Services.IEmailSender,
                SecureIncidentReportingSystem.Services.SmtpEmailSender>();

            builder.Services.AddControllersWithViews();

var app = builder.Build();

            // Seed roles and the initial administrator
            using (var scope = app.Services.CreateScope())
            {
                var logger = scope.ServiceProvider
                    .GetRequiredService<ILogger<Program>>();

                try
                {
                    var roleManager = scope.ServiceProvider
                        .GetRequiredService<RoleManager<IdentityRole>>();

                    var userManager = scope.ServiceProvider
                        .GetRequiredService<UserManager<ApplicationUser>>();

                    string[] roles =
                    {
                        "Admin",
                        "Manager",
                        "Analyst",
                        "Reporter"
                    };

                    foreach (var roleName in roles)
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                        {
                            var roleResult = await roleManager.CreateAsync(
                                new IdentityRole(roleName));

                            if (!roleResult.Succeeded)
                            {
                                throw new Exception(
                                    $"Could not create role {roleName}: " +
                                    string.Join(", ",
                                        roleResult.Errors.Select(e => e.Description)));
                            }
                        }
                    }

                    var adminEmail = app.Configuration[
                        "InitialAdmin:Email"];

                    var adminPassword = app.Configuration[
                        "InitialAdmin:Password"];

                    var firstName = app.Configuration[
                        "InitialAdmin:FirstName"] ?? "System";

                    var lastName = app.Configuration[
                        "InitialAdmin:LastName"] ?? "Administrator";

                    if (string.IsNullOrWhiteSpace(adminEmail) ||
                        string.IsNullOrWhiteSpace(adminPassword))
                    {
                        logger.LogWarning(
                            "Initial administrator settings are missing. " +
                            "Role seeding was completed, but no administrator was created.");
                    }
                    else
                    {
                        var adminUser = await userManager.FindByEmailAsync(
                            adminEmail);

                        if (adminUser == null)
                        {
                            adminUser = new ApplicationUser
                            {
                                UserName = adminEmail,
                                Email = adminEmail,
                                FirstName = firstName,
                                LastName = lastName,
                                EmailConfirmed = true,
                                IsActive = true
                            };

                            var createResult = await userManager.CreateAsync(
                                adminUser, adminPassword);

                            if (!createResult.Succeeded)
                            {
                                throw new Exception(
                                    "Administrator creation failed: " +
                                    string.Join(", ",
                                        createResult.Errors.Select(e => e.Description)));
                            }

                            logger.LogInformation(
                                "Initial administrator account created.");
                        }

                        if (!await userManager.IsInRoleAsync(
                            adminUser, "Admin"))
                        {
                            var roleResult = await userManager.AddToRoleAsync(
                                adminUser, "Admin");

                            if (!roleResult.Succeeded)
                            {
                                throw new Exception(
                                    "Could not assign Admin role: " +
                                    string.Join(", ",
                                        roleResult.Errors.Select(e => e.Description)));
                            }
                        }

                        logger.LogInformation(
                            "Initial administrator has the Admin role.");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Could not seed Identity roles or administrator.");
                    throw;
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting(); 

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            await app.RunAsync();
        }
    }
}
