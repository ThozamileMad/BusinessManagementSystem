namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class BusinessReportViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int TotalSales { get; set; }
        public decimal AverageSaleValue { get; set; }

        public List<WeeklyRevenueViewModel> WeeklyRevenues { get; set; }

        public List<BestSellingProductViewModel> BestSellingProducts { get; set; }




    }
}
