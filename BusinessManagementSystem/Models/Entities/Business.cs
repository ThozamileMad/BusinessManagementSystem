using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BusinessManagementSystem.Models.Entities
{
    [Index(nameof(Email), IsUnique = true)]
    public class Business
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Business name is required")]
        [StringLength(150, ErrorMessage = "Business name cannot exceed 150 characters.")]
        public string BusinessName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string? PhoneNumber { get; set; }

        [StringLength(255, ErrorMessage = "Address cannot exceed 255 characters.")]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public ICollection<UserOrganization> UserOrganizations { get; set; } = new List<UserOrganization>();

        public ICollection<Product> Products { get; set; } = new List<Product>();

        public ICollection<Category> Categories { get; set; } = new List<Category>();

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
