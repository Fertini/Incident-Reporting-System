namespace SecureIncidentReportingSystem.Models
{
    public class InvestigationNote
    {
        public int Id { get; set; }

        public int IncidentId { get; set; }

        public string AuthorId { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;

        public bool IsConfidential { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public Incident? Incident { get; set; }

        public ApplicationUser? Author { get; set; }
    }
}