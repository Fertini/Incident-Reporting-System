
using System.ComponentModel.DataAnnotations;

namespace SecureIncidentReportingSystem.ViewModels
{
    public class CreateIncidentViewModel
    {
        [Required(ErrorMessage = "Incident title is required.")]
        [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
        [Display(Name = "Incident title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide an incident description.")]
        [Display(Name = "Incident description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an incident category.")]
        [Display(Name = "Incident category")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Please select the incident severity.")]
        public string Severity { get; set; } = string.Empty;
    }
}
