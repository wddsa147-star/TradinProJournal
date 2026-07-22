using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.Models
{
    public class Trade
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public string Symbol { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty; // e.g., Crypto, Forex, Stocks
        public string Direction { get; set; } = "Long"; // Long or Short

        public decimal EntryPrice { get; set; }
        public decimal? ExitPrice { get; set; }
        public decimal PositionSize { get; set; }
        public decimal StopLoss { get; set; }
        public decimal TakeProfit { get; set; }

        public decimal RiskAmount { get; set; }
        public decimal RewardAmount { get; set; }
        public decimal RiskRewardRatio { get; set; }

        public decimal NetProfitLoss { get; set; }
        public decimal ReturnPercentage { get; set; }

        public DateTime EntryDate { get; set; }
        public DateTime? ExitDate { get; set; }

        public int? StrategyId { get; set; }
        public Strategy? Strategy { get; set; }

        public int ConfidenceLevel { get; set; } // e.g., 1 to 5
        public string Status { get; set; } = "Closed"; // Open, Closed

        // Audit & Analytics support properties
        public bool IsDeleted { get; set; } = false;
        public string? PsychologyStatus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<TradeScreenshot> Screenshots { get; set; } = new List<TradeScreenshot>();
        public ICollection<TradeNote> TradeNotes { get; set; } = new List<TradeNote>();
        public ICollection<TradeTag> TradeTags { get; set; } = new List<TradeTag>();
    }
}