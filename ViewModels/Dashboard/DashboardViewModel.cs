using System.Collections.Generic;
using TradinProJournal.Core.ViewModels.Analytics;
using TradinProJournal.Core.ViewModels.Trades;

namespace TradinProJournal.Core.ViewModels.Dashboard
{
    public class DashboardViewModel
    {
        // Account Summary
        public decimal AccountBalance { get; set; }
        public decimal TotalNetPnL { get; set; }
        public decimal TotalReturnPercentage { get; set; }

        // Trading Performance KPIs
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal WinRatePercentage { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }
        public decimal Expectancy { get; set; }

        // Risk Analytics
        public decimal MaximumDrawdown { get; set; }
        public decimal CurrentDrawdown { get; set; }
        public decimal AverageRiskRewardRatio { get; set; }

        // Streak Analytics
        public int CurrentWinningStreak { get; set; }
        public int CurrentLosingStreak { get; set; }

        // Psychology Tracking
        public decimal AverageMoodScore { get; set; }
        public int EmotionalTradesCount { get; set; }

        // Charts & Visualizations
        public List<EquityCurvePointViewModel> EquityCurve { get; set; } = new List<EquityCurvePointViewModel>();
        public List<DrawdownPointViewModel> DrawdownCurve { get; set; } = new List<DrawdownPointViewModel>();

        // Recent Activity
        public IEnumerable<TradeSummaryViewModel> RecentTrades { get; set; } = new List<TradeSummaryViewModel>();
    }
}