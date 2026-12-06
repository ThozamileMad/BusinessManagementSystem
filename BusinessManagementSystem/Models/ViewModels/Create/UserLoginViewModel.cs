using System.ComponentModel.DataAnnotations;

namespace BusinessManagementSystem.Models.ViewModels.Create
{
    public class UserLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; }
    }
}
