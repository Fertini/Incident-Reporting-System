namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class ManagerViewModel : DashboardViewModelBase
    {
        public int Unassigned { get; set; }
        public int CriticalOpen { get; set; }
        public int PendingReview => AwaitingReview;
    }
}
