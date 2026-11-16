using Microsoft.AspNetCore.Mvc;

namespace SecureIncidentReportingSystem.Controllers
{
    public class IncidentsController : Controller
    {
        public async Task<IActionResult> Index()
        {
            // Fetch all incidents from the database
            var incidents = await Db.Incidents.ToListAsync();
            return View(incidents);
        }

        public async Task<IActionResult> Details(int id)
        {
            // Fetch incident details from the database based on the provided id
            var incident = await Db.Incidents.FindAsync(id);
            if (incident == null)
            {
                return NotFound();
            }
            return View(incident);
        }

        public async Task<IActionResult> Create()
        {
            // Return the view for creating a new incident
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            // Fetch incident details for editing based on the provided id
            var incident = await Db.Incidents.FindAsync(id);
            if (incident == null)
            {
                return NotFound();
            }
            return View(incident);
        }

        public async Task<IActionResult> Delete(int id)
        {
            // Fetch incident details for deletion based on the provided id
            var incident = await Db.Incidents.FindAsync(id);
            if (incident == null)
            {
                return NotFound();
            }
            return View(incident);
        }

        public async Task<IActionResult> AssignAnalyst (int id)
        {
            // Fetch incident details for assigning an analyst based on the provided id
            var incident = await Db.Incidents.FindAsync(id);
            if (incident == null)
            {
                return NotFound();
            }
            return View(incident);
        }

        public async Task<IActionResult> MyIncidents ()
        {
            // Fetch incidents assigned to the currently logged-in analyst
            var user = await UserManager.GetUserAsync(User);
            var myIncidents = await Db.Incidents
                .Where(i => i.AssignedAnalystId == user!.Id)
                .ToListAsync();
            return View(myIncidents);
        }
    }
}
