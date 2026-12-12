namespace BusinessManagementSystem.Models.ViewModels.Display
{
    public class RevenueOverviewViewModel
    {
        public decimal Average { get; set; }
        public decimal Revenue { get; set; }
        public decimal StockValue { get; set; }
        public decimal TotalSales { get; set; }
        public decimal GrossProfit { get; set; }
        public int Sales { get; set; }
        public List<RevenueChartViewModel> RevenueChartViewModels { get; set; } = new List<RevenueChartViewModel>();

    }
}
