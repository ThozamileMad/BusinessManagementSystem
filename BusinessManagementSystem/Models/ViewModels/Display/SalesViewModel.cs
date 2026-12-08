namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class SalesViewModel
    {
        public int Id { get; set; }

        public string EmployeeName { get; set; }

        public DateTime SaleDate { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
