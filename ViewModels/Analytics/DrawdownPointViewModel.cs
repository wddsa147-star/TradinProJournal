using System;

namespace TradinProJournal.Core.ViewModels.Analytics
{
    public class DrawdownPointViewModel
    {
        // Timeline
        public DateTime Date { get; set; }

        // Drawdown Values
        public decimal DrawdownAmount { get; set; }
        public decimal DrawdownPercentage { get; set; }

        // Equity Reference
        public decimal AccountBalance { get; set; }
        public decimal PeakBalance { get; set; }

        // Recovery Tracking
        public bool IsRecoveryPoint { get; set; }
    }
}