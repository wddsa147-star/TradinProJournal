using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.ViewModels.Analytics
{
    public class DrawdownViewModel
    {
        // Maximum Drawdown
        public decimal MaxDrawdownAmount { get; set; }
        public decimal MaxDrawdownPercentage { get; set; }

        // Current Drawdown
        public decimal CurrentDrawdownAmount { get; set; }
        public decimal CurrentDrawdownPercentage { get; set; }

        // Drawdown Timeline
        public DateTime? PeakDate { get; set; }
        public DateTime? TroughDate { get; set; }

        // Recovery Analysis
        public int RecoveryPeriodDays { get; set; }
        public int LongestRecoveryPeriodDays { get; set; }
        public bool IsRecovered { get; set; }

        // Statistics
        public int TotalDrawdownPeriods { get; set; }

        // Chart.js Data
        public List<DrawdownPointViewModel> DrawdownCurve { get; set; } = new List<DrawdownPointViewModel>();
    }
}