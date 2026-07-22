using System;
using System.Collections.Generic;
using TradinProJournal.Core.ViewModels.Trades;

namespace TradinProJournal.Core.ViewModels.Strategies
{
    public class StrategyDetailViewModel
    {
        // Basic Information
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Trade Statistics
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }

        // Performance Metrics
        public decimal WinRate { get; set; }
        public decimal TotalPnL { get; set; }
        public decimal AverageTradePnL { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal Expectancy { get; set; }

        // Risk Analytics
        public decimal AverageRiskRewardRatio { get; set; }
        public decimal MaximumDrawdown { get; set; }

        // Activity Tracking
        public DateTime? LastUsedDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Recent Activity
        public IEnumerable<TradeSummaryViewModel> RecentTrades { get; set; } = new List<TradeSummaryViewModel>();
    }
}