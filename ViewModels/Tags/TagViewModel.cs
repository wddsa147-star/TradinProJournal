using System;

namespace TradinProJournal.Core.ViewModels.Tags
{
    public class TagViewModel
    {
        // Basic Information
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ColorHex { get; set; }

        // Usage Statistics
        public int TradeCount { get; set; }
        public int WinningTrades { get; set; }
        public int LosingTrades { get; set; }

        // Performance Analytics
        public decimal TotalPnL { get; set; }
        public decimal WinRate { get; set; }
        public decimal AverageTradePnL { get; set; }

        // Activity Tracking
        public DateTime? LastUsedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}