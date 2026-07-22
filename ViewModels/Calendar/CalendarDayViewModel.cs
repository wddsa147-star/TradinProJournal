using System;

namespace TradinProJournal.Core.ViewModels.Calendar
{
    public class CalendarDayViewModel
    {
        // Calendar Information
        public DateTime Date { get; set; }
        public bool IsCurrentMonth { get; set; } = true;

        // Trading Performance
        public decimal TotalPnL { get; set; }
        public decimal ReturnPercentage { get; set; }
        public int TradeCount { get; set; }
        public int WinningTradesCount { get; set; }
        public int LosingTradesCount { get; set; }
        public decimal WinRate { get; set; }

        // Risk Metrics
        public decimal Drawdown { get; set; }
        public decimal AverageRiskRewardRatio { get; set; }

        // Psychology Journal
        public string? PsychologyStatus { get; set; }
        public int AverageMoodScore { get; set; }

        // Attachments / Review
        public int ScreenshotCount { get; set; }

        // UI Helpers
        public bool HasTrades => TradeCount > 0;
        public bool IsWinningDay => TotalPnL > 0;
        public bool IsLosingDay => TotalPnL < 0;
    }
}