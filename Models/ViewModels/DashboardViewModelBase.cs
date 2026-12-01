
namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public abstract class DashboardViewModelBase
    {
        public string DisplayName { get; set; } = "";

        public Dictionary<string, int> ByStatus { get; set; }
            = new(StringComparer.OrdinalIgnoreCase);

        public List<ChartPoint> ByCategory { get; set; } = new();

        public List<ChartPoint> BySeverity { get; set; } = new();

        public List<Incident> Recent { get; set; } = new();
        public List<ChartPoint> ByCategory { get; set; } = new();   // doughnut chart
        public List<ChartPoint> BySeverity { get; set; } = new();   // bar chart (Low → Critical)

        public int Count(string status) =>
            ByStatus.TryGetValue(status, out var n) ? n : 0;

        public int Total => ByStatus.Values.Sum();

        public int Resolved => Count("Resolved") + Count("Closed");

        public int Open => Total - Resolved - Count("Rejected");

        public int AwaitingReview => Count("Submitted") + Count("UnderReview");

        public string Greeting =>
            DateTime.Now.Hour < 12 ? "morning" :
            DateTime.Now.Hour < 18 ? "afternoon" : "evening";
    }
}