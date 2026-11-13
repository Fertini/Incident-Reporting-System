
using Microsoft.AspNetCore.Identity;

namespace SecureIncidentReportingSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<Incident> ReportedIncidents { get; set; }
            = new List<Incident>();

        public ICollection<CaseAssignment> AnalystAssignments { get; set; }
            = new List<CaseAssignment>();

        public ICollection<CaseUpdate> CaseUpdates { get; set; }
            = new List<CaseUpdate>();

        public ICollection<Evidence> UploadedEvidence { get; set; }
            = new List<Evidence>();
    }
}
