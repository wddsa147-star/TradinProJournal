using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Analytics
{
    public class DrawdownViewModel
    {
        public decimal MaxDrawdownAmount { get; set; }
        public decimal MaxDrawdownPercentage { get; set; }
        public DateTime PeakDate { get; set; }
        public DateTime TroughDate { get; set; }
        public int RecoveryDurationDays { get; set; }
        
        // Elite Enterprise Risk Extensions
        public decimal RecoveryPercentage { get; set; }
        public int TotalDrawdownPeriods { get; set; }

        // Charting Arrays
        public List<string> DrawdownChartLabels { get; set; } = new List<string>();
        public List<decimal> DrawdownChartValues { get; set; } = new List<decimal>();
    }
}