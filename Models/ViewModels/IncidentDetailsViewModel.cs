using Microsoft.AspNetCore.Mvc.Rendering;

namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class IncidentDetailsViewModel
    {
        public Incident Incident { get; set; } = default!;
        public List<CaseAssignment> Assignments { get; set; } = new();
        public List<Evidence> Evidence { get; set; } = new();
        public List<CaseUpdate> Updates { get; set; } = new();
        public List<SelectListItem> Analysts { get; set; } = new();   // filled for managers only
    }
}
