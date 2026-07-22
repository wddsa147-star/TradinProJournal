using System;
using System.Collections.Generic;
using System.Linq;
using TradinProJournal.Models;

namespace TradinProJournal.Services
{
    public interface ITradingAnalyticsService
    {
        DashboardMetrics CalculateMetrics(IEnumerable<Trade> trades);
    }

    public class TradingAnalyticsService : ITradingAnalyticsService
    {
        public DashboardMetrics CalculateMetrics(IEnumerable<Trade> trades)
        {
            var closedTrades = trades.Where(t => t.Status == TradeStatus.Win || t.Status == TradeStatus.Loss).ToList();
            var totalTrades = closedTrades.Count;
            var totalPnL = closedTrades.Sum(t => t.NetPnL);
            var winningTrades = closedTrades.Count(t => t.Status == TradeStatus.Win);
            var winRate = totalTrades > 0 ? (decimal)winningTrades / totalTrades * 100 : 0;

            var totalWins = closedTrades.Where(t => t.NetPnL > 0).Sum(t => t.NetPnL);
            var totalLosses = Math.Abs(closedTrades.Where(t => t.NetPnL < 0).Sum(t => t.NetPnL));
            var profitFactor = totalLosses > 0 ? totalWins / totalLosses : totalWins > 0 ? totalWins : 0;

            return new DashboardMetrics
            {
                TotalPnL = totalPnL,
                TotalTrades = totalTrades,
                WinRate = winRate,
                ProfitFactor = profitFactor
            };
        }
    }
}
