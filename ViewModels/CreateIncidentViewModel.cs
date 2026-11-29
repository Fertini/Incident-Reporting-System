
using System.ComponentModel.DataAnnotations;

namespace SecureIncidentReportingSystem.ViewModels
{
    public class CreateIncidentViewModel
    {
        [Required(ErrorMessage = "Please enter an incident title.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe the incident.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an incident category.")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Please select the incident severity.")]
        public string Severity { get; set; } = string.Empty;
    }
}
