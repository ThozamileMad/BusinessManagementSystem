using Microsoft.EntityFrameworkCore;

namespace BusinessManagementSystem.Models.ViewModels.Display
{
    [Index(nameof(Email), IsUnique = true)]
    public class BusinessSettingsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
