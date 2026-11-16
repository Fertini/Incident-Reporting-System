using Microsoft.AspNetCore.Mvc;

namespace SecureIncidentReportingSystem.Controllers
{
    public class ReporterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
