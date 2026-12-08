using Microsoft.AspNetCore.Mvc.Rendering;

namespace BusinessManagementSystem.Models.ViewModels.Create
{
    public class CreateEmployeeViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }
        public IEnumerable<SelectListItem> Roles { get; set; }
    }
}
