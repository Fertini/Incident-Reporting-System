
using SecureIncidentReportingSystem.Models;

namespace SecureIncidentReportingSystem.ViewModels
{
    public class IncidentDetailsViewModel
    {
        public Incident Incident { get; set; } = new();

        public List<Evidence> Evidences { get; set; } = new();

        public List<IncidentAssignment> Assignments { get; set; } = new();

        public List<IncidentHistory> History { get; set; } = new();
    }
}
