using System.ComponentModel.DataAnnotations;

namespace BusinessManagementSystem.Models.ViewModels.Create
{
    public class BusinessRegistrationViewModel
    {
        [Required(ErrorMessage = "Business name is required")]
        [StringLength(150)]
        public string BusinessName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(150)]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [StringLength(255)]
        public string? Address { get; set; }
    }
}
