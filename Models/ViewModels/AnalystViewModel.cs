namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class AnalystViewModel : DashboardViewModelBase
    {
        public int Assigned => Count("Assigned");
        public int Investigating => Count("Investigating");
    }
}