using Microsoft.EntityFrameworkCore;
using TradinProJournal.Data;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public class RiskMetricsService
    {
        private readonly ApplicationDbContext _context;

        public RiskMetricsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RiskMetricsViewModel> GetRiskMetricsAsync(string userId, decimal riskFreeRate = 0.02m)
        {
            var pnls = await _context.Trades
                .AsNoTracking()
                .Where(t => t.UserId == userId && !t.IsDeleted && t.Status != TradeStatus.Open)
                .OrderBy(t => t.TradeDate)
                .Select(t => t.NetPnL)
                .ToListAsync();

            if (!pnls.Any())
            {
                return new RiskMetricsViewModel();
            }

            int count = pnls.Count;
            decimal totalPnL = pnls.Sum();
            decimal avgPnL = pnls.Average();

            // Total Volatility (Standard Deviation)
            double sumOfSquares = pnls.Sum(pnl => Math.Pow((double)(pnl - avgPnL), 2));
            double stdDev = count > 1 ? Math.Sqrt(sumOfSquares / (count - 1)) : 0;

            // Downside Volatility (Negative Returns Variance across losing trades)
            var negativePnLs = pnls.Where(pnl => pnl < 0).ToList();
            double downsideSumOfSquares = negativePnLs.Sum(pnl => Math.Pow((double)pnl, 2));
            double downsideStdDev = negativePnLs.Any() ? Math.Sqrt(downsideSumOfSquares / negativePnLs.Count) : 0;

            // Daily Risk Free Rate
            decimal dailyRiskFree = riskFreeRate / 252m;

            // Sharpe Ratio
            decimal sharpeRatio = stdDev > 0 ? (decimal)((double)(avgPnL - dailyRiskFree) / stdDev) : 0;

            // Sortino Ratio
            decimal sortinoRatio = downsideStdDev > 0 ? (decimal)((double)(avgPnL - dailyRiskFree) / downsideStdDev) : 0;

            // Value at Risk (VaR 95% Historical Percentile)
            var sortedPnLs = pnls.OrderBy(pnl => pnl).ToList();
            int percentileIndex = (int)Math.Ceiling(count * 0.05) - 1;
            percentileIndex = Math.Clamp(percentileIndex, 0, count - 1);
            decimal valueAtRisk95 = Math.Abs(sortedPnLs[percentileIndex]);

            // Additional Trade Performance Metrics
            decimal largestWin = pnls.Max();
            decimal largestLoss = Math.Abs(pnls.Min());
            decimal winRate = count > 0 ? Math.Round((decimal)pnls.Count(p => p > 0) / count * 100, 2) : 0;
            decimal lossRate = count > 0 ? Math.Round((decimal)pnls.Count(p => p < 0) / count * 100, 2) : 0;

            // Maximum Drawdown Calculation
            decimal peak = decimal.MinValue;
            decimal maxDrawdown = 0;
            decimal runningEquity = 0;

            foreach (var pnl in pnls)
            {
                runningEquity += pnl;
                if (runningEquity > peak)
                {
                    peak = runningEquity;
                }
                decimal dd = peak - runningEquity;
                if (dd > maxDrawdown)
                {
                    maxDrawdown = dd;
                }
            }

            // Recovery Factor & Calmar Ratio
            decimal recoveryFactor = maxDrawdown > 0 ? Math.Round(totalPnL / maxDrawdown, 2) : 0;
            decimal annualReturn = count > 0 ? (totalPnL / count) * 252m : 0;
            decimal calmarRatio = maxDrawdown > 0 ? Math.Round(annualReturn / maxDrawdown, 2) : 0;

            return new RiskMetricsViewModel
            {
                TotalTradesEvaluated = count,
                AveragePnL = Math.Round(avgPnL, 2),
                StandardDeviation = Math.Round((decimal)stdDev, 2),
                DownsideDeviation = Math.Round((decimal)downsideStdDev, 2),
                SharpeRatio = Math.Round(sharpeRatio, 2),
                SortinoRatio = Math.Round(sortinoRatio, 2),
                ValueAtRisk95 = Math.Round(valueAtRisk95, 2),
                MaxDrawdown = Math.Round(maxDrawdown, 2),
                RecoveryFactor = recoveryFactor,
                CalmarRatio = calmarRatio,
                LargestWin = Math.Round(largestWin, 2),
                LargestLoss = Math.Round(largestLoss, 2),
                WinRate = winRate,
                LossRate = lossRate
            };
        }
    }

    public class RiskMetricsViewModel
    {
        public int TotalTradesEvaluated { get; set; }
        public decimal AveragePnL { get; set; }
        public decimal StandardDeviation { get; set; }
        public decimal DownsideDeviation { get; set; }
        public decimal SharpeRatio { get; set; }
        public decimal SortinoRatio { get; set; }
        public decimal ValueAtRisk95 { get; set; }
        public decimal MaxDrawdown { get; set; }
        public decimal RecoveryFactor { get; set; }
        public decimal CalmarRatio { get; set; }
        public decimal LargestWin { get; set; }
        public decimal LargestLoss { get; set; }
        public decimal WinRate { get; set; }
        public decimal LossRate { get; set; }
    }
}