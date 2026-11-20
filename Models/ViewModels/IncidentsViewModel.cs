namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class IncidentsViewModel
    {
        public string Title { get; set; } = "Incidents";
        public string Subtitle { get; set; } = "";
        public List<Incident> Incidents { get; set; } = new();
    }
}
 