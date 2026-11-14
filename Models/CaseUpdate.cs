
using SecureIncidentReportingSystem.Models.Enums;

namespace SecureIncidentReportingSystem.Models
{
    public class CaseUpdate
    {
        public int Id { get; set; }

        public int IncidentId { get; set; }

        public Incident Incident { get; set; } = null!;

        public string AuthorId { get; set; } = string.Empty;

        public ApplicationUser Author { get; set; } = null!;

        public CaseUpdateType UpdateType { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
