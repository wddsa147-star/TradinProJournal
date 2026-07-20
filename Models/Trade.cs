using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradinProJournal.Models
{
    public class Trade
    {

        public int Id { get; set; }


        // ==================================================
        // USER RELATION
        // ==================================================

        [Required]
        public string UserId { get; set; } = string.Empty;


        public ApplicationUser? User { get; set; }



        // ==================================================
        // BASIC INFORMATION
        // ==================================================

        [Required]
        [StringLength(50)]
        public string TradeId { get; set; } = string.Empty;


        [Required]
        [StringLength(20)]
        public string AccountType { get; set; } = string.Empty;


        [StringLength(100)]
        public string? AccountName { get; set; }


        [Required]
        [StringLength(50)]
        public string Broker { get; set; } = string.Empty;


        [Required]
        [StringLength(30)]
        public string Market { get; set; } = string.Empty;


        [Required]
        [StringLength(30)]
        public string InstrumentType { get; set; } = string.Empty;


        [Required]
        [StringLength(50)]
        public string Symbol { get; set; } = string.Empty;


        [StringLength(200)]
        public string? CompanyName { get; set; }


        [StringLength(50)]
        public string? Exchange { get; set; }


        [StringLength(50)]
        public string? Sector { get; set; }


        [StringLength(50)]
        public string? Industry { get; set; }



        // ==================================================
        // DIRECTION
        // ==================================================

        [Required]
        [StringLength(10)]
        public string Side { get; set; } = "Long";


        [StringLength(30)]
        public string? PositionType { get; set; }


        [StringLength(50)]
        public string? Strategy { get; set; }


        [StringLength(50)]
        public string? Setup { get; set; }


        [StringLength(50)]
        public string? Playbook { get; set; }



        // ==================================================
        // ENTRY
        // ==================================================

        [Column(TypeName = "datetime2")]
        public DateTime EntryDate { get; set; }


        [Column(TypeName = "datetime2")]
        public DateTime? EntryTime { get; set; }


        [Column(TypeName = "decimal(18,8)")]
        public decimal EntryPrice { get; set; }


        [Column(TypeName = "decimal(18,4)")]
        public decimal Quantity { get; set; }


        [Column(TypeName = "decimal(18,4)")]
        public decimal FilledQuantity { get; set; }


        [Column(TypeName = "decimal(18,8)")]
        public decimal EntryValue { get; set; }



        // ==================================================
        // EXIT
        // ==================================================

        [Column(TypeName = "datetime2")]
        public DateTime? ExitDate { get; set; }


        [Column(TypeName = "datetime2")]
        public DateTime? ExitTime { get; set; }


        [Column(TypeName = "decimal(18,8)")]
        public decimal ExitPrice { get; set; }


        [Column(TypeName = "decimal(18,8)")]
        public decimal ExitValue { get; set; }



        // ==================================================
        // RISK MANAGEMENT
        // ==================================================

        [Column(TypeName = "decimal(18,8)")]
        public decimal StopLoss { get; set; }


        [Column(TypeName = "decimal(18,8)")]
        public decimal TakeProfit { get; set; }


        [Column(TypeName = "decimal(18,8)")]
        public decimal RiskRewardRatio { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal RiskPercent { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal AccountBalance { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal RiskAmount { get; set; }



        // ==================================================
        // POSITION SIZE
        // ==================================================

        [Column(TypeName = "decimal(18,4)")]
        public decimal LotSize { get; set; }



        [Column(TypeName = "decimal(18,2)")]
        public decimal RMultiple { get; set; }



        // ==================================================
        // RESULT
        // ==================================================

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossProfitLoss { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal NetProfitLoss { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Commission { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Fees { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Swap { get; set; }


        [StringLength(50)]
        public string? Result { get; set; }


        [StringLength(50)]
        public string? TradeResult { get; set; }


        [StringLength(50)]
        public string? TradeStatus { get; set; }        // ==================================================
        // PERFORMANCE
        // ==================================================

        public double WinRateContribution { get; set; }


        public int HoldingMinutes { get; set; }


        public double HoldingHours { get; set; }


        public int TradeScore { get; set; }



        // ==================================================
        // PSYCHOLOGY
        // ==================================================

        [StringLength(50)]
        public string? EmotionBefore { get; set; }


        [StringLength(50)]
        public string? EmotionDuring { get; set; }


        [StringLength(50)]
        public string? EmotionAfter { get; set; }


        public int DisciplineRating { get; set; }


        public int StressLevel { get; set; }


        [StringLength(1000)]
        public string? Mistakes { get; set; }


        [StringLength(1000)]
        public string? LessonsLearned { get; set; }


        [StringLength(1000)]
        public string? Notes { get; set; }



        // ==================================================
        // SCREENSHOTS
        // ==================================================

        [StringLength(500)]
        public string? EntryScreenshot { get; set; }


        [StringLength(500)]
        public string? ExitScreenshot { get; set; }


        [StringLength(500)]
        public string? ChartBefore { get; set; }


        [StringLength(500)]
        public string? ChartAfter { get; set; }


        [StringLength(500)]
        public string? ExtraScreenshot1 { get; set; }


        [StringLength(500)]
        public string? ExtraScreenshot2 { get; set; }



        // ==================================================
        // TAGS / CATEGORY
        // ==================================================

        [StringLength(50)]
        public string? Session { get; set; }


        [StringLength(50)]
        public string? MarketCondition { get; set; }


        [StringLength(50)]
        public string? TimeFrame { get; set; }


        [StringLength(500)]
        public string? Tags { get; set; }



        // ==================================================
        // MARKET ANALYSIS
        // ==================================================

        [StringLength(50)]
        public string? Trend { get; set; }


        [StringLength(50)]
        public string? Volatility { get; set; }


        [StringLength(50)]
        public string? NewsImpact { get; set; }



        // ==================================================
        // TRADE PLAN
        // ==================================================

        [StringLength(2000)]
        public string? TradePlan { get; set; }


        [StringLength(1000)]
        public string? EntryReason { get; set; }


        [StringLength(1000)]
        public string? ExitReason { get; set; }



        // ==================================================
        // AI SYSTEM
        // ==================================================

        public bool AIReviewed { get; set; }


        public int AIScore { get; set; }


        [StringLength(3000)]
        public string? AIComment { get; set; }


        [StringLength(3000)]
        public string? AIAnalysis { get; set; }


        [StringLength(3000)]
        public string? AIRecommendations { get; set; }


        public bool AIRecommendationApplied { get; set; }



        // ==================================================
        // STATUS FLAGS
        // ==================================================

        public bool IsDeleted { get; set; } = false;


        public bool IsArchived { get; set; } = false;


        public bool IsFavorite { get; set; } = false;


        public DateTime? DeletedAt { get; set; }



        // ==================================================
        // DATE TRACKING
        // ==================================================

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;


        public DateTime UpdatedAt { get; set; }
            = DateTime.UtcNow;



        // ==================================================
        // COMPATIBILITY PROPERTIES
        // ==================================================

        [NotMapped]
        public decimal ProfitLoss
        {
            get => GrossProfitLoss;
            set => GrossProfitLoss = value;
        }



        [NotMapped]
        public decimal NetProfit
        {
            get => NetProfitLoss;
            set => NetProfitLoss = value;
        }



        [NotMapped]
        public string? Emotion
        {
            get => EmotionDuring;
            set => EmotionDuring = value;
        }



        [NotMapped]
        public int DisciplineScore
        {
            get => DisciplineRating;
            set => DisciplineRating = value;
        }



        [NotMapped]
        public string? Mistake
        {
            get => Mistakes;
            set => Mistakes = value;
        }



        [NotMapped]
        public string? LessonLearned
        {
            get => LessonsLearned;
            set => LessonsLearned = value;
        }



        [NotMapped]
        public string? ScreenshotPath
        {
            get => EntryScreenshot;
            set => EntryScreenshot = value;
        }



        [NotMapped]
        public string? Timeframe
        {
            get => TimeFrame;
            set => TimeFrame = value;
        }



        [NotMapped]
        public string? Pair
        {
            get => Symbol;
            set => Symbol = value ?? "";
        }



        [NotMapped]
        public string? Direction
        {
            get => Side;
            set => Side = value ?? "Long";
        }



        [NotMapped]
        public DateTime TradeDate
        {
            get => EntryDate;
            set => EntryDate = value;
        }



        // ==================================================
        // RELATIONSHIPS
        // ==================================================

        public ICollection<TradeImage> TradeImages { get; set; }
            = new List<TradeImage>();


        public ICollection<TradeTag> TradeTags { get; set; }
            = new List<TradeTag>();


        public ICollection<TradeNote> TradeNotes { get; set; }
            = new List<TradeNote>();


        public AIReview? AIReview { get; set; }
// ==================================================
// PHASE 12 COMPATIBILITY
// ==================================================


/// <summary>
/// Risk Reward Ratio compatibility property
/// Maps to RiskRewardRatio field
/// </summary>
[NotMapped]
public decimal RRRatio
{
    get
    {
        return RiskRewardRatio;
    }

    set
    {
        RiskRewardRatio = value;
    }
}



/// <summary>
/// Confidence level of the trade
/// Saved in database
/// </summary>
public int ConfidenceLevel { get; set; }



/// <summary>
/// Compatibility name for RiskAmount
/// </summary>
[NotMapped]
public decimal AccountRiskAmount
{
    get
    {
        return RiskAmount;
    }

    set
    {
        RiskAmount = value;
    }
}
    }
}