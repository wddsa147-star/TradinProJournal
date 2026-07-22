using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Calendar
{
    public class CalendarMonthViewModel
    {
        // Calendar Information
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        
        // Monthly Performance
        public decimal TotalMonthlyPnL { get; set; }
        public decimal MonthlyReturnPercentage { get; set; }
        public int TotalMonthlyTrades { get; set; }
        public int WinningDays { get; set; }
        public int LosingDays { get; set; }
        public decimal MonthlyWinRate { get; set; }

        // Risk Summary
        public decimal MaximumDrawdown { get; set; }
        public decimal AverageRiskRewardRatio { get; set; }

        // Best / Worst Days
        public DateTime? BestTradingDay { get; set; }
        public decimal BestDayProfit { get; set; }
        public DateTime? WorstTradingDay { get; set; }
        public decimal WorstDayLoss { get; set; }

        // Psychology Summary
        public decimal AverageMoodScore { get; set; }

        // Review Tracking
        public int TotalScreenshots { get; set; }

        // Calendar Days Collection
        public List<CalendarDayViewModel> Days { get; set; } = new List<CalendarDayViewModel>();
    }
}