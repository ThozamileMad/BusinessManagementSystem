using BusinessManagementSystem.Models.ViewModels.Display;

namespace BusinessManagementSystem.Models.ViewModels
{
    public class SalesDetailedViewModel
    {
        public List<SalesViewModel> Sales { get; set; } = new List<SalesViewModel>();
        public SalesAggregateViewModel Aggregate { get; set; }

    }
}
