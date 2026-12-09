
namespace SecureIncidentReportingSystem.Models
{
    public class Evidence
    {
        public int Id { get; set; }

        public int IncidentId { get; set; }

        public Incident Incident { get; set; } = null!;

        public string UploadedById { get; set; } = string.Empty;

        public ApplicationUser UploadedBy { get; set; } = null!;

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

        public EvidenceContent? Content { get; set; }
    }
}
