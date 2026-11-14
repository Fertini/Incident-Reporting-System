
using SecureIncidentReportingSystem.Models.Enums;

namespace SecureIncidentReportingSystem.Models
{
    public class Incident
    {
        public int Id { get; set; }

        public string ReferenceNumber { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? AffectedSystem { get; set; }

        public IncidentSeverity Severity { get; set; }

        public IncidentStatus Status { get; set; }
            = IncidentStatus.Submitted;

        public int CategoryId { get; set; }

        public IncidentCategory Category { get; set; } = null!;

        public string ReporterId { get; set; } = string.Empty;

        public ApplicationUser Reporter { get; set; } = null!;

        public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<CaseAssignment> Assignments { get; set; }
            = new List<CaseAssignment>();

        public ICollection<CaseUpdate> Updates { get; set; }
            = new List<CaseUpdate>();

        public ICollection<Evidence> EvidenceItems { get; set; }
            = new List<Evidence>();
    }
}
