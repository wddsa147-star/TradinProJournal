using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Analytics
{
    public class PerformanceAnalyticsViewModel
    {
        // Account Performance
        public decimal TotalNetPnL { get; set; }
        public decimal CurrentAccountBalance { get; set; }
        public decimal TotalReturnPercentage { get; set; }

        // Trade Statistics
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal WinRatePercentage { get; set; }

        // Profit Analysis
        public decimal TotalGrossProfit { get; set; }
        public decimal TotalGrossLoss { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }
        public decimal LargestWin { get; set; }
        public decimal LargestLoss { get; set; }
        public decimal Expectancy { get; set; }

        // Risk Analytics
        public decimal MaximumDrawdown { get; set; }
        public decimal CurrentDrawdown { get; set; }
        public decimal SharpeRatio { get; set; }
        public decimal AverageRiskRewardRatio { get; set; }

        // Streak Analytics
        public int CurrentWinningStreak { get; set; }
        public int CurrentLosingStreak { get; set; }
        public int BestWinningStreak { get; set; }
        public int WorstLosingStreak { get; set; }

        // Duration
        public TimeSpan AverageHoldingTime { get; set; }

        // Charts & Curves
        public List<EquityCurvePointViewModel> EquityCurve { get; set; } = new List<EquityCurvePointViewModel>();
        public List<DrawdownPointViewModel> DrawdownCurve { get; set; } = new List<DrawdownPointViewModel>();

        // Category Breakdowns
        public Dictionary<string, decimal> ProfitByStrategy { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> ProfitByMarket { get; set; } = new Dictionary<string, decimal>();
    }
}