using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Analytics
{
    public class PerformanceAnalyticsViewModel
    {
        // Core Performance & Account
        public decimal CumulativeNetProfit { get; set; }
        public decimal TotalReturnPercentage { get; set; }
        public decimal CurrentAccountBalance { get; set; }

        // Trade Statistics
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal WinRate { get; set; }
        public decimal LossRate { get; set; }

        // Profit & Loss Analysis
        public decimal GrossProfit { get; set; }
        public decimal GrossLoss { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal Expectancy { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }

        // Risk Analytics
        public decimal SharpeRatio { get; set; }
        public decimal MaximumDrawdown { get; set; }
        public decimal CurrentDrawdown { get; set; }
        public decimal AverageRiskRewardRatio { get; set; }

        // Best / Worst Trades & Days
        public decimal LargestWin { get; set; }
        public decimal LargestLoss { get; set; }
        public decimal BestTradingDay { get; set; }
        public decimal WorstTradingDay { get; set; }

        // Trade Duration & Streaks
        public TimeSpan AverageHoldingTime { get; set; }
        public int CurrentWinningStreak { get; set; }
        public int CurrentLosingStreak { get; set; }
        public int BestWinningStreak { get; set; }
        public int WorstLosingStreak { get; set; }

        // Charting Curves
        public List<string> EquityCurveLabels { get; set; } = new List<string>();
        public List<decimal> EquityCurveValues { get; set; } = new List<decimal>();
        public List<decimal> DrawdownCurveValues { get; set; } = new List<decimal>();

        // Comparative & Calendar Analytics
        public Dictionary<string, decimal> ProfitByMarket { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> ProfitByStrategy { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> MonthlyPerformance { get; set; } = new Dictionary<string, decimal>();

        // Psychology & Behavioral Analytics
        public Dictionary<string, int> PsychologyDistribution { get; set; } = new Dictionary<string, int>();
        public decimal AverageMoodScore { get; set; }
    }
}