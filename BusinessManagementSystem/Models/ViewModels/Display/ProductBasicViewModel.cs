namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class ProductBasicViewModel
    {
        public int Id { get; set; }

        public string ProductName { get; set; }

        public decimal SellingPrice { get; set; }

        public int QuantityInStock { get; set; }
    }
}
