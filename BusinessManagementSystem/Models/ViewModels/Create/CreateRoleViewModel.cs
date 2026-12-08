using System.ComponentModel.DataAnnotations;

namespace BusinessManagementSystem.Models.ViewModels.Create
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(50, ErrorMessage = "Role name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [StringLength(255, ErrorMessage = "Role description cannot exceed 255 characters.")]
        public string? Description { get; set; }
    }
}
