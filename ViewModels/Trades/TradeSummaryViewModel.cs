using System;

namespace TradinProJournal.Core.ViewModels.Trades
{
    public class TradeSummaryViewModel
    {
        public int Id { get; set; }
        public string Symbol { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public string Direction { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal EntryPrice { get; set; }
        public decimal? ExitPrice { get; set; }
        public decimal NetProfitLoss { get; set; }
        public decimal ReturnPercentage { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime? ExitDate { get; set; }
        public string? StrategyName { get; set; }

        // Enterprise Dashboard Extensions
        public decimal? RiskRewardRatio { get; set; }
        public int SetupQuality { get; set; }
        public string? PsychologyStatus { get; set; }
    }
}