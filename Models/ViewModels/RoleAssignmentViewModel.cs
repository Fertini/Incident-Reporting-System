using System.ComponentModel.DataAnnotations;

namespace SecureIncidentReportingSystem.Models.ViewModels
{
    public class RoleAssignmentViewModel
    {
        public string UserId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; } = "Reporter";

        public List<string> Roles { get; set; } = new();

        public bool IsActive { get; set; } = true;

        public bool EmailConfirmed { get; set; }
    }
}
