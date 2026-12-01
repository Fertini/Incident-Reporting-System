
using System.ComponentModel.DataAnnotations;

namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class ReportIncidentViewModel
    {
        public string ReferenceNumber = $"INC-{DateTime.UtcNow.Year}-{DateTime.UtcNow:MMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";        [Required(ErrorMessage = "Incident title is required")]
        [StringLength(200, ErrorMessage = "Title must be 200 characters or fewer")]
        [Display(Name = "Incident Title")]
        public string IncidentTitle { get; set; } = "";

        [Display(Name = "Incident Severity")]
        public string IncidentSeverity { get; set; } = "low";

        [Required(ErrorMessage = "Please select an incident category")]
        [Display(Name = "Incident Category")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Incident description is required")]
        [StringLength(4000, ErrorMessage = "Description must be 4000 characters or fewer")]
        [Display(Name = "Incident Description")]
        public string IncidentDescription { get; set; } = "";

        [Required(ErrorMessage = "Affected system is required")]
        [Display(Name = "Affected System")]
        public string? AffectedSystem { get; set; }

        [Display(Name = "Incident Evidence (Optional)")]
        public IFormFile? IncidentEvidence { get; set; }

        [StringLength(500, ErrorMessage = "Evidence description must be 500 characters or fewer")]
        [Display(Name = "Evidence Description")]
        public string? EvidenceDescription { get; set; }
    }
}
