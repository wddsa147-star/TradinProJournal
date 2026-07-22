using System;

namespace TradinProJournal.Models
{
    public class DailyCalendarSummary
    {
        public DateTime Date { get; set; }
        public decimal TotalPnL { get; set; }
        public int TradeCount { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }
    }
}
