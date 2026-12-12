namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }

        public int TotalSales { get; set; }

        public int TotalLowStockProducts { get; set; }

        public int TotalEmployees { get; set; }
        public List<RevenueOverviewViewModel> RevenueViewModels { get; set; } = new List<RevenueOverviewViewModel>();
    }
}
