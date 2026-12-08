namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }

        public int TotalSales { get; set; }

        public int TotalRevenue { get; set; }

        public int LowStockProducts { get; set; }

        public List<SaleSummaryViewModel> RecentSales { get; set; } = new List<SaleSummaryViewModel>();
        public List<ProductSummaryViewModel> LowStockProductSummaries { get; set; } = new List<ProductSummaryViewModel>();

    }
}
