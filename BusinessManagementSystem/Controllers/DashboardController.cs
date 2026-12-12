using BusinessManagementSystem.Data;
using BusinessManagementSystem.Models.Entities;
using BusinessManagementSystem.Models.ViewModels.Display;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BusinessManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<int>> GetTotals()
        {
            var totalProducts = await _context.Products
                .CountAsync(p => p.BusinessId == 1);

            var totalSales = await _context.Sales
                .CountAsync(p => p.BusinessId == 1);

            var totalLowStockProducts = await _context.Products
                .CountAsync(p => p.BusinessId == 1 && p.QuantityInStock < 15);

            var totalEmployees = await _context.UserOrganizations
                .CountAsync(uo => uo.BusinessId == 1 && uo.RoleId != 1);

            return new List<int>
            {
                totalProducts,
                totalSales,
                totalLowStockProducts,
                totalEmployees
            };
        }

        private static Expression<Func<SaleItem, bool>> IsIdAndToday()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            return si => si.Sale.BusinessId == 1 &&
                   si.Sale.SaleDate >= today &&
                   si.Sale.SaleDate < tomorrow;
        }

        private static Expression<Func<SaleItem, bool>> IsIdAndWeek()
        {
            DateTime today = DateTime.Today;
            int difference = ((int)today.DayOfWeek + 6) % 7;
            DateTime startOfTheWeek = today.AddDays(-difference);
            DateTime endOfTheWeek = startOfTheWeek.AddDays(7);

            return si => si.Sale.BusinessId == 1 &&
                   si.Sale.SaleDate >= startOfTheWeek &&
                   si.Sale.SaleDate < endOfTheWeek;
        }

        private static Expression<Func<SaleItem, bool>> IsIdAndMonth()
        {
            DateTime today = DateTime.Today;
            DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);
            DateTime endOfMonth = startOfMonth.AddMonths(1);

            return si => si.Sale.BusinessId == 1 &&
                   si.Sale.SaleDate >= startOfMonth &&
                   si.Sale.SaleDate < endOfMonth;
        }

        private static Expression<Func<SaleItem, bool>> IsIdAndSpecificMonthsAgo(int Months)
        {
            DateTime today = DateTime.Today;
            DateTime monthsAgo = DateTime.Today.AddMonths(Months);

            return si => si.Sale.BusinessId == 1 &&
                   si.Sale.SaleDate >= monthsAgo &&
                   si.Sale.SaleDate <= DateTime.Now;
        }

        private static Expression<Func<SaleItem, bool>> IsIdAndYear()
        {
            DateTime today = DateTime.Today;
            DateTime startOfYear = new DateTime(today.Year, 1, 1);
            DateTime endOfYear = startOfYear.AddYears(1);

            return si => si.Sale.BusinessId == 1 &&
                   si.Sale.SaleDate >= startOfYear &&
                   si.Sale.SaleDate < endOfYear;
        }


        public async Task<List<decimal>> GetRevenues()
        {

            var todaysRevenue = await _context.SaleItems
                .Where(IsIdAndToday())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            var weekRevenue = await _context.SaleItems
                .Where(IsIdAndWeek())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            var monthRevenue = await _context.SaleItems
                .Where(IsIdAndMonth())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            var yearRevenue = await _context.SaleItems
                .Where(IsIdAndYear())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            return new List<decimal>
            {
                todaysRevenue,
                weekRevenue,
                monthRevenue,
                yearRevenue
            };
        }

        public async Task<List<int>> GetSales()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            int difference = ((int)today.DayOfWeek + 6) % 7;
            DateTime startOfTheWeek = today.AddDays(-difference);
            DateTime endOfTheWeek = startOfTheWeek.AddDays(7);

            DateTime startOfMonth = new DateTime(today.Year, today.Month, 1);
            DateTime endOfMonth = startOfMonth.AddMonths(1);

            DateTime startOfYear = new DateTime(today.Year, 1, 1);
            DateTime endOfYear = startOfYear.AddYears(1);

            var todaysSales = await _context.Sales
                .CountAsync(
                   s => s.BusinessId == 1 &&
                   s.SaleDate >= today &&
                   s.SaleDate < tomorrow
                );

            var weekSales = await _context.Sales
                .CountAsync(
                   s => s.BusinessId == 1 &&
                   s.SaleDate >= startOfTheWeek &&
                   s.SaleDate < endOfTheWeek
                 );

            var monthSales = await _context.Sales
                .CountAsync(
                   s => s.BusinessId == 1 &&
                   s.SaleDate >= startOfMonth &&
                   s.SaleDate < endOfMonth
                 );

            var yearSales = await _context.Sales
                .CountAsync(
                   s => s.BusinessId == 1 &&
                   s.SaleDate >= startOfYear &&
                   s.SaleDate < endOfYear
                );

            return new List<int>
            {
                todaysSales,
                weekSales,
                monthSales,
                yearSales
            };
        }

        public async Task<List<RevenueChartViewModel>> GetTodayChartFigures()
        {
            var todaysChartFigures = await _context.SaleItems
                .Where(IsIdAndToday())
                .GroupBy(si => (si.Sale.SaleDate.Hour / 2) * 2)
                .Select(g => new
                {
                    Hour = g.Key,
                    Sales = g.Sum(si => si.UnitPrice * si.Quantity),
                    Purchases = g.Sum(si => si.Product.PurchasePrice * si.Quantity)
                })
                .ToListAsync();


            return todaysChartFigures
                .Select(x =>
                    new RevenueChartViewModel
                    {
                        Label = x.Hour.ToString(),
                        Sales = x.Sales,
                        Purchases = x.Purchases
                    }
                )
                .ToList();
        }

        public async Task<List<RevenueChartViewModel>> GetWeekChartFigures()
        {
            var weekChartFigures = await _context.SaleItems
                .Where(IsIdAndWeek())
                .GroupBy(si => si.Sale.SaleDate.DayOfWeek)
                .Select(g => new
                {
                    Day = g.Key,
                    Sales = g.Sum(si => si.UnitPrice * si.Quantity),
                    Purchases = g.Sum(si => si.Product.PurchasePrice * si.Quantity)
                })
                .ToListAsync();

            return weekChartFigures
                .Select(x => new RevenueChartViewModel
                {
                    Label = x.Day.ToString(),
                    Sales = x.Sales,
                    Purchases = x.Purchases
                })
                .ToList();
        }

        public async Task<List<RevenueChartViewModel>> GetMonthChartFigures()
        {
            var monthChartFigures = await _context.SaleItems
                .Where(IsIdAndSpecificMonthsAgo(-5))
                .GroupBy(si => si.Sale.SaleDate.Month)
                .Select(g => new
                {
                    Day = g.Key,
                    Sales = g.Sum(si => si.UnitPrice * si.Quantity),
                    Purchases = g.Sum(si => si.Product.PurchasePrice * si.Quantity)
                })
                .ToListAsync();

            return monthChartFigures
                .Select(x => new RevenueChartViewModel
                {
                    Label = x.Day.ToString(),
                    Sales = x.Sales,
                    Purchases = x.Purchases
                })
                .ToList();
        }

        public async Task<List<RevenueChartViewModel>> GetYearChartFigures()
        {

            var yearChartFigures = await _context.SaleItems
                .Where(IsIdAndYear())
                .GroupBy(si => new
                {
                    si.Sale.SaleDate.Year,
                    si.Sale.SaleDate.Month
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Sales = g.Sum(si => si.UnitPrice * si.Quantity),
                    Purchases = g.Sum(si => si.Product.PurchasePrice * si.Quantity)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            return yearChartFigures
                .Select(x => new RevenueChartViewModel
                {
                    Label = new DateTime(x.Year, x.Month, 1).ToString("MMMM"),
                    Sales = x.Sales,
                    Purchases = x.Purchases
                })
                .ToList();
        }

        public async Task<List<decimal>> GetAverages()
        {
            var todayAverageSale = await _context.SaleItems
                .Where(IsIdAndToday())
                .AverageAsync(si => (decimal?)(si.UnitPrice * si.Quantity)) ?? 0;

            var weekAverageSale = await _context.SaleItems
                .Where(IsIdAndWeek())
                .AverageAsync(si => (decimal?)(si.UnitPrice * si.Quantity)) ?? 0;

            var monthAverageSale = await _context.SaleItems
                .Where(IsIdAndMonth())
                .AverageAsync(si => (decimal?)(si.UnitPrice * si.Quantity)) ?? 0;

            var yearAverageSale = await _context.SaleItems
                .Where(IsIdAndYear())
                .AverageAsync(si => (decimal?)(si.UnitPrice * si.Quantity)) ?? 0;

            return new List<decimal>
            {
                todayAverageSale,
                weekAverageSale,
                monthAverageSale,
                yearAverageSale
            };
        }

        public async Task<List<decimal>> GetStockValues()
        {
            var todayStockValue = await _context.SaleItems
                .Where(IsIdAndToday())
                .SumAsync(si => si.Product.PurchasePrice * si.Product.QuantityInStock);

            var weekStockValue = await _context.SaleItems
                .Where(IsIdAndWeek())
                .SumAsync(si => si.Product.PurchasePrice * si.Product.QuantityInStock);

            var monthStockValue = await _context.SaleItems
                .Where(IsIdAndMonth())
                .SumAsync(si => si.Product.PurchasePrice * si.Product.QuantityInStock);

            var yearStockValue = await _context.SaleItems
                .Where(IsIdAndYear())
                .SumAsync(si => si.Product.PurchasePrice * si.Product.QuantityInStock);

            return new List<decimal>
            {
                todayStockValue,
                weekStockValue,
                monthStockValue,
                yearStockValue
            };
        }

        public async Task<List<decimal>> GetTotalSales()
        {
            var todayStockValue = await _context.SaleItems
                .Where(IsIdAndToday())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            var weekStockValue = await _context.SaleItems
                .Where(IsIdAndWeek())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            var monthStockValue = await _context.SaleItems
                .Where(IsIdAndMonth())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            var yearStockValue = await _context.SaleItems
                .Where(IsIdAndYear())
                .SumAsync(si => si.UnitPrice * si.Quantity);

            return new List<decimal>
            {
                todayStockValue,
                weekStockValue,
                monthStockValue,
                yearStockValue
            };
        }

        public async Task<List<decimal>> GetGrossProfit()
        {
            var todayGrossProfit = await _context.SaleItems
                .Where(IsIdAndToday())
                .SumAsync(
                    si => (si.UnitPrice * si.Quantity) -
                    (si.Product.PurchasePrice * si.Quantity)
                );

            var weekGrossProfit = await _context.SaleItems
                .Where(IsIdAndWeek())
                .SumAsync(
                    si => (si.UnitPrice * si.Quantity) -
                    (si.Product.PurchasePrice * si.Quantity)
                );

            var monthGrossProfit = await _context.SaleItems
                .Where(IsIdAndMonth())
                .SumAsync(
                    si => (si.UnitPrice * si.Quantity) -
                    (si.Product.PurchasePrice * si.Quantity)
                );

            var yearGrossProfit = await _context.SaleItems
                .Where(IsIdAndYear())
                .SumAsync(
                    si => (si.UnitPrice * si.Quantity) -
                    (si.Product.PurchasePrice * si.Quantity)
                );

            return new List<decimal>
            {
                todayGrossProfit,
                weekGrossProfit,
                monthGrossProfit,
                yearGrossProfit
            };
        }

        public async Task<IActionResult> Index()
        {
            List<int> Totals = await GetTotals();
            List<decimal> Averages = await GetAverages();
            List<decimal> Revenues = await GetRevenues();
            List<decimal> StockValues = await GetStockValues();
            List<decimal> TotalSales = await GetTotalSales();
            List<decimal> GrossProfit = await GetGrossProfit();
            List<int> Sales = await GetSales();
            var chartViewModels = new List<List<RevenueChartViewModel>>
            {
                await GetTodayChartFigures(),
                await GetWeekChartFigures(),
                await GetMonthChartFigures(),
                await GetYearChartFigures()
            };

            List<RevenueOverviewViewModel> revenueOverviewViewModels = new List<RevenueOverviewViewModel>();

            for (int i = 0; i < 4; i++)
            {
                revenueOverviewViewModels.Add(
                     new RevenueOverviewViewModel
                     {
                         Average = Averages[i],
                         Revenue = Revenues[i],
                         StockValue = StockValues[i],
                         TotalSales = TotalSales[i],
                         GrossProfit = GrossProfit[i],
                         Sales = Sales[i],
                         RevenueChartViewModels = chartViewModels[i]
                     }
                );
            }

            DashboardViewModel dashboardViewModel = new DashboardViewModel
            {
                TotalProducts = Totals[0],
                TotalSales = Totals[1],
                TotalLowStockProducts = Totals[2],
                TotalEmployees = Totals[3],
                RevenueViewModels = revenueOverviewViewModels
            };

            return View(dashboardViewModel);
        }
    }
}
