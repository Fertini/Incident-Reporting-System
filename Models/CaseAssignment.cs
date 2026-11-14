
namespace SecureIncidentReportingSystem.Models
{
    public class CaseAssignment
    {
        public int Id { get; set; }

        public int IncidentId { get; set; }

        public Incident Incident { get; set; } = null!;

        public string AnalystId { get; set; } = string.Empty;

        public ApplicationUser Analyst { get; set; } = null!;

        public string AssignedById { get; set; } = string.Empty;

        public ApplicationUser AssignedBy { get; set; } = null!;

        public DateTime AssignedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? UnassignedAtUtc { get; set; }

        public string? AssignmentNote { get; set; }
    }
}
