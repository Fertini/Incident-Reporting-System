using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureIncidentReportingSystem.Models;

namespace SecureIncidentReportingSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole("Manager")) return RedirectToAction("Dashboard", "Manager");
        if (User.IsInRole("Reporter")) return RedirectToAction("Dashboard", "Reporter");
        if (User.IsInRole("Analyst")) return RedirectToAction("Dashboard", "Analyst");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return Forbid();
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
