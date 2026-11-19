
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SecureIncidentReportingSystem.ViewModels
{
    public class AssignIncidentViewModel
    {
        [Required]
        public int IncidentId { get; set; }

        [Required(ErrorMessage = "Please select a Security Analyst.")]
        [Display(Name = "Security Analyst")]
        public int AssignedToEmployeeId { get; set; }

        [StringLength(500)]
        [Display(Name = "Assignment Notes")]
        public string Notes { get; set; } = string.Empty;

        public string IncidentTitle { get; set; } = string.Empty;

        public List<SelectListItem> SecurityAnalysts { get; set; }
            = new List<SelectListItem>();
    }
}
