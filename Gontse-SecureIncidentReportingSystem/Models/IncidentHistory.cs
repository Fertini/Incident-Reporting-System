
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureIncidentReportingSystem.Models
{
    public class IncidentHistory
    {
        [Key]
        public int HistoryId { get; set; }

        [Required]
        public int IncidentId { get; set; }

        [ForeignKey(nameof(IncidentId))]
        public Incident? Incident { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public Employee? Employee { get; set; }

        [Required]
        [StringLength(50)]
        public string PreviousStatus { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NewStatus { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;

        public DateTime DateChanged { get; set; } = DateTime.Now;
    }
}
