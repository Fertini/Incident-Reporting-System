
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureIncidentReportingSystem.Models
{
    public class Incident
    {
        [Key]
        public int IncidentId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        [Required]
        [StringLength(20)]
        public string Severity { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Reported";

        [Required]
        public int ReportedByEmployeeId { get; set; }

        [ForeignKey(nameof(ReportedByEmployeeId))]
        public Employee? ReportedByEmployee { get; set; }

        public DateTime DateReported { get; set; } = DateTime.Now;
    }
}
