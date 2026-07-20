using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Pages.Analytics
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public IndexModel(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }



        // ==========================================
        // SUMMARY STATISTICS
        // ==========================================

        public int TotalTrades { get; set; }

        public int WinningTrades { get; set; }

        public int LosingTrades { get; set; }

        public decimal WinRate { get; set; }

        public decimal TotalProfitLoss { get; set; }

        public decimal AverageWin { get; set; }

        public decimal AverageLoss { get; set; }

        public decimal ProfitFactor { get; set; }

        public decimal Expectancy { get; set; }

        public decimal MaxDrawdown { get; set; }



        // ==========================================
        // CHART DATA
        // ==========================================

        public List<string> EquityLabels { get; set; }
            = new();


        public List<decimal> EquityValues { get; set; }
            = new();



        public List<string> MonthlyLabels { get; set; }
            = new();


        public List<decimal> MonthlyProfit { get; set; }
            = new();



        public List<string> StrategyLabels { get; set; }
            = new();


        public List<decimal> StrategyProfit { get; set; }
            = new();



        // ==========================================
        // PAGE LOAD
        // ==========================================

        public async Task OnGetAsync()
        {
            await LoadStatisticsAsync();

            await LoadEquityCurveAsync();

            await LoadMonthlyPerformanceAsync();

            await LoadStrategyPerformanceAsync();
        }
        // ==========================================
        // LOAD MAIN STATISTICS
        // ==========================================

        private async Task LoadStatisticsAsync()
        {
            var userId =
                _userManager.GetUserId(User);



            var trades =
                await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .ToListAsync();



            if (!trades.Any())
            {
                return;
            }



            TotalTrades =
                trades.Count;



            WinningTrades =
                trades.Count(t =>
                    t.NetProfitLoss > 0);



            LosingTrades =
                trades.Count(t =>
                    t.NetProfitLoss < 0);



            TotalProfitLoss =
                Math.Round(
                    trades.Sum(t =>
                        t.NetProfitLoss),
                    2);



            WinRate =
                Math.Round(
                    ((decimal)WinningTrades /
                    TotalTrades) * 100,
                    2);



            decimal winningAmount =
                trades
                .Where(t =>
                    t.NetProfitLoss > 0)
                .Sum(t =>
                    t.NetProfitLoss);



            decimal losingAmount =
                trades
                .Where(t =>
                    t.NetProfitLoss < 0)
                .Sum(t =>
                    Math.Abs(
                        t.NetProfitLoss));



            if (WinningTrades > 0)
            {
                AverageWin =
                    Math.Round(
                        winningAmount /
                        WinningTrades,
                        2);
            }



            if (LosingTrades > 0)
            {
                AverageLoss =
                    Math.Round(
                        losingAmount /
                        LosingTrades,
                        2);
            }



            if (losingAmount > 0)
            {
                ProfitFactor =
                    Math.Round(
                        winningAmount /
                        losingAmount,
                        2);
            }



            Expectancy =
                Math.Round(
                    (
                    ((decimal)WinningTrades / TotalTrades)
                    *
                    AverageWin
                    )
                    -
                    (
                    ((decimal)LosingTrades / TotalTrades)
                    *
                    AverageLoss
                    ),
                    2);



            CalculateDrawdown(trades);
        }



        // ==========================================
        // DRAWDOWN
        // ==========================================

        private void CalculateDrawdown(
            List<Trade> trades)
        {

            decimal balance = 0;

            decimal peak = 0;

            decimal drawdown = 0;



            foreach (var trade in trades
                .OrderBy(t => t.EntryDate))
            {

                balance +=
                    trade.NetProfitLoss;



                if (balance > peak)
                {
                    peak = balance;
                }



                decimal current =
                    peak - balance;



                if (current > drawdown)
                {
                    drawdown = current;
                }

            }



            MaxDrawdown =
                Math.Round(
                    drawdown,
                    2);
        }
        // ==========================================
        // EQUITY CURVE DATA
        // ==========================================

        private async Task LoadEquityCurveAsync()
        {
            var userId =
                _userManager.GetUserId(User);



            var trades =
                await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .OrderBy(t =>
                    t.EntryDate)
                .ToListAsync();



            decimal balance = 0;



            foreach (var trade in trades)
            {

                balance +=
                    trade.NetProfitLoss;



                EquityLabels.Add(
                    trade.EntryDate
                    .ToString("MMM dd"));



                EquityValues.Add(
                    Math.Round(
                        balance,
                        2));

            }
        }





        // ==========================================
        // MONTHLY PERFORMANCE
        // ==========================================

        private async Task LoadMonthlyPerformanceAsync()
        {
            var userId =
                _userManager.GetUserId(User);



            var trades =
                await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .ToListAsync();



            var monthly =
                trades
                .GroupBy(t =>
                    new
                    {
                        t.EntryDate.Year,
                        t.EntryDate.Month
                    })
                .OrderBy(x =>
                    x.Key.Year)
                .ThenBy(x =>
                    x.Key.Month);



            foreach (var month in monthly)
            {

                MonthlyLabels.Add(
                    $"{month.Key.Month}/{month.Key.Year}");



                MonthlyProfit.Add(
                    Math.Round(
                        month.Sum(t =>
                            t.NetProfitLoss),
                        2));

            }
        }





        // ==========================================
        // STRATEGY PERFORMANCE
        // ==========================================

        private async Task LoadStrategyPerformanceAsync()
        {

            var userId =
                _userManager.GetUserId(User);



            var trades =
                await _context.Trades
                .AsNoTracking()
                .Where(t =>
                    t.UserId == userId &&
                    !t.IsDeleted)
                .ToListAsync();



            var strategies =
                trades
                .Where(t =>
                    !string.IsNullOrEmpty(
                        t.Strategy))
                .GroupBy(t =>
                    t.Strategy);



            foreach (var strategy in strategies)
            {

                StrategyLabels.Add(
                    strategy.Key ??
                    "Unknown");



                StrategyProfit.Add(
                    Math.Round(
                        strategy.Sum(t =>
                            t.NetProfitLoss),
                        2));

            }

        }


        // ==========================================
        // PROFIT COLOR HELPER
        // ==========================================

        public string GetProfitClass(
            decimal value)
        {
            if (value > 0)
            {
                return "text-success";
            }


            if (value < 0)
            {
                return "text-danger";
            }


            return "text-secondary";
        }

    }
}