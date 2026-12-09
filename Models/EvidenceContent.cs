namespace SecureIncidentReportingSystem.Models
{
    public class EvidenceContent
    {
        public int EvidenceId { get; set; }

        public Evidence Evidence { get; set; } = null!;

        public byte[] Data { get; set; } = Array.Empty<byte>();
    }
}
