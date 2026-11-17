
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureIncidentReportingSystem.Models
{
    public class Evidence
    {
        [Key]
        public int EvidenceId { get; set; }

        [Required]
        public int IncidentId { get; set; }

        [ForeignKey(nameof(IncidentId))]
        public Incident? Incident { get; set; }

        [Required]
        [StringLength(150)]
        public string EvidenceName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [StringLength(100)]
        public string? FileType { get; set; }

        [Required]
        public int UploadedByEmployeeId { get; set; }

        [ForeignKey(nameof(UploadedByEmployeeId))]
        public Employee? UploadedByEmployee { get; set; }

        public DateTime DateUploaded { get; set; } = DateTime.Now;
    }
}
