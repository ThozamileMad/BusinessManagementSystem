using Microsoft.AspNetCore.Mvc.Rendering;

namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class RoleNameViewModel
    {
        public int RoleId { get; set; }
        public IEnumerable<SelectListItem> Roles { get; set; }

    }
}
