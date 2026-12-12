using Microsoft.AspNetCore.Mvc.Rendering;

namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class EditFormProductViewModel
    {
        public string ProductName { get; set; }

        public string Description { get; set; }

        public string SKU { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

        public decimal PurchasePrice { get; set; }

        public decimal SellingPrice { get; set; }

        public int QuantityInStock { get; set; }

        public bool IsActive { get; set; }

    }
}
