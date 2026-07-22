using System;

namespace TradinProJournal.Core.ViewModels.Analytics
{
    public class EquityCurvePointViewModel
    {
        // Timeline
        public DateTime Date { get; set; }

        // Trade Sequence
        public int TradeNumber { get; set; }

        // Performance
        public decimal TradePnL { get; set; }
        public decimal CumulativePnL { get; set; }

        // Account Tracking
        public decimal AccountBalance { get; set; }

        // Risk Tracking
        public decimal Drawdown { get; set; }
    }
}