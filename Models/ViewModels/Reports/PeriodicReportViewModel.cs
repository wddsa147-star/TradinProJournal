using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Reports
{
    public class PeriodicReportViewModel
    {
        // Period Information
        public string PeriodType { get; set; } = "Monthly"; // Daily, Weekly, Monthly
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        // Core Performance
        public decimal TotalNetProfit { get; set; }
        public decimal TotalReturnPercentage { get; set; }
        public int TotalTrades { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
        public decimal WinRate { get; set; }
        
        // Profit Analysis
        public decimal GrossProfit { get; set; }
        public decimal GrossLoss { get; set; }
        public decimal ProfitFactor { get; set; }
        public decimal AverageWin { get; set; }
        public decimal AverageLoss { get; set; }
        public decimal Expectancy { get; set; }

        // Risk Metrics
        public decimal MaximumDrawdown { get; set; }
        public decimal AverageRiskRewardRatio { get; set; }

        // Best / Worst Performance Records
        public decimal BestTrade { get; set; }
        public decimal WorstTrade { get; set; }
        public DateTime? BestTradingDay { get; set; }
        public DateTime? WorstTradingDay { get; set; }

        // Psychology Report
        public decimal AverageMoodScore { get; set; }
        public Dictionary<string, int> PsychologyDistribution { get; set; } = new Dictionary<string, int>();

        // Strategy & Market Analysis
        public Dictionary<string, decimal> ProfitByStrategy { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> ProfitByMarket { get; set; } = new Dictionary<string, decimal>();

        // Chart Data (Chart.js Integration)
        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<decimal> ChartValues { get; set; } = new List<decimal>();

        // Period Breakdown
        public Dictionary<string, decimal> PeriodBreakdown { get; set; } = new Dictionary<string, decimal>();
    }
}