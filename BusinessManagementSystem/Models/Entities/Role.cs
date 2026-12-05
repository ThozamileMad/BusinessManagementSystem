using System.ComponentModel.DataAnnotations;

namespace BusinessManagementSystem.Models.Entities
{
    public class Role
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(50, ErrorMessage = "Role name cannot exceed 50 characters.")]
        public string Name { get; set; }

        [StringLength(255, ErrorMessage = "Role description cannot exceed 255 characters.")]
        public string? Description { get; set; }

        public ICollection<UserOrganization> UserOrganizations { get; set; } = new List<UserOrganization>();
    }
}
