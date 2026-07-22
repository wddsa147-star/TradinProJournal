using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TradinProJournal.Core.Interfaces.Repositories;
using TradinProJournal.Core.Interfaces.Services;
using TradinProJournal.Core.ViewModels.Dashboard;

namespace TradinProJournal.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardViewModel> GetDashboardMetricsAsync(string userId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("User ID is required.", nameof(userId));

            var trades = (await _unitOfWork.Trades.GetAllByUserIdAsync(userId, cancellationToken))
                .OrderBy(t => t.EntryDate)
                .ToList();

            var totalTrades = trades.Count;
            var winningTrades = trades.Where(t => t.NetPnL > 0).ToList();
            var losingTrades = trades.Where(t => t.NetPnL < 0).ToList();

            var totalPnL = trades.Sum(t => t.NetPnL);
            var winRate = totalTrades > 0 ? (decimal)winningTrades.Count / totalTrades * 100 : 0;

            var grossProfit = winningTrades.Sum(t => t.NetPnL);
            var grossLoss = losingTrades.Sum(t => t.NetPnL); // This will be negative
            var profitFactor = grossLoss != 0 ? grossProfit / Math.Abs(grossLoss) : 0;

            var largestWin = winningTrades.Any() ? winningTrades.Max(t => t.NetPnL) : 0;
            var largestLoss = losingTrades.Any() ? losingTrades.Min(t => t.NetPnL) : 0;

            var averageWin = winningTrades.Any() ? winningTrades.Average(t => t.NetPnL) : 0;
            var averageLoss = losingTrades.Any() ? losingTrades.Average(t => t.NetPnL) : 0;

            // Equity Curve Calculation
            decimal balance = 0;
            var equityCurve = trades.Select(t =>
            {
                balance += t.NetPnL;
                return new EquityPointViewModel
                {
                    Date = t.EntryDate,
                    Balance = balance
                };
            }).ToList();

            // Drawdown Calculation
            decimal peak = equityCurve.FirstOrDefault()?.Balance ?? 0;
            decimal maxDrawdown = 0;
            decimal currentDrawdown = 0;

            foreach (var point in equityCurve)
            {
                if (point.Balance > peak)
                {
                    peak = point.Balance;
                }
                var drawdown = peak - point.Balance;
                if (drawdown > maxDrawdown)
                {
                    maxDrawdown = drawdown;
                }
                currentDrawdown = drawdown;
            }

            return new DashboardViewModel
            {
                TotalTrades = totalTrades,
                WinningTradesCount = winningTrades.Count,
                LosingTradesCount = losingTrades.Count,
                TotalNetPnL = totalPnL,
                WinRate = winRate,
                ProfitFactor = profitFactor,
                LargestWin = largestWin,
                LargestLoss = largestLoss,
                AverageWin = averageWin,
                AverageLoss = averageLoss,
                MaxDrawdown = maxDrawdown,
                CurrentDrawdown = currentDrawdown,
                RecentTrades = trades.OrderByDescending(t => t.EntryDate)
                    .Take(5)
                    .Select(t => new RecentTradeViewModel
                    {
                        Id = t.Id,
                        Symbol = t.Symbol,
                        Type = t.Type,
                        NetPnL = t.NetPnL,
                        EntryDate = t.EntryDate
                    })
                    .ToList(),
                EquityCurve = equityCurve
            };
        }
    }
}