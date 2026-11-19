
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureIncidentReportingSystem.Models
{
    public class IncidentAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required]
        public int IncidentId { get; set; }

        [ForeignKey(nameof(IncidentId))]
        public Incident? Incident { get; set; }

        [Required]
        public int AssignedToEmployeeId { get; set; }

        [ForeignKey(nameof(AssignedToEmployeeId))]
        public Employee? AssignedEmployee { get; set; }

        [Required]
        public int AssignedByEmployeeId { get; set; }

        [ForeignKey(nameof(AssignedByEmployeeId))]
        public Employee? AssigningEmployee { get; set; }

        public DateTime AssignedDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
    }
}
