using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class ReportIncidentViewModel
    {
        public string ReferenceNumber = $"INC-{DateTime.UtcNow.Year}-{DateTime.UtcNow.ToString("MMdd")}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

        [Required(ErrorMessage = "Incident title is required")]
        [RegularExpression(@"^[A-Za-z\s]*$", ErrorMessage = "Enter a valid title")]
        [StringLength(200, ErrorMessage = "Title must be 200 characters or fewer")]
        [Display(Name = "Incident Title")]
        public string IncidentTitle { get; set; } = "";

        [Display(Name = "Incident Severity")]
        public string IncidentSeverity { get; set; } = "low";

        [Required(ErrorMessage = "Please select an incident category")]
        [Display(Name = "Incident Category")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Incident description is required")]
        [StringLength(4000, ErrorMessage = "Description must be 4000 character or fewer")]
        [Display(Name = "Incident Description")]
        public string IncidentDescription { get; set; } = "";

        [Required(ErrorMessage = "Affected system is required")]
        [Display(Name = "Affected System")]
        public string? AffectedSystem { get; set; }

        [Required(ErrorMessage = "Evidence is required(Please attach evidence (JPG, PNG, or PDF)")]
        [Display(Name = "Incident Evidence")]
        public IFormFile? IncidentEvidence { get; set; }

    }
}
