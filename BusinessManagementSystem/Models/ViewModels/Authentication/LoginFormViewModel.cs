using System.ComponentModel.DataAnnotations;

namespace BusinessManagementSystem.Models.ViewModels.Authentication
{
    public class LoginFormViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(255, ErrorMessage = "Password cannot exceed 255 characters.")]
        public string Password { get; set; }
    }
}
