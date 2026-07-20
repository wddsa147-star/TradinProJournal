using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradinProJournal.Models
{
    public class AIReview
    {

        public int Id { get; set; }



        // ==========================================
        // USER / TRADE RELATION
        // ==========================================


        [Required]
        public string UserId { get; set; } = string.Empty;



        public int TradeId { get; set; }



        [ForeignKey(nameof(TradeId))]
        public Trade? Trade { get; set; }





        // ==========================================
        // AI SCORE
        // ==========================================


        [Range(0,100)]
        public int TradingScore { get; set; }



        [Range(0,100)]
        public int RiskScore { get; set; }



        [Range(0,100)]
        public int PsychologyScore { get; set; }



        [Range(0,100)]
        public int StrategyScore { get; set; }





        // ==========================================
        // AI ANALYSIS
        // ==========================================


        public string? MarketAnalysis { get; set; }



        public string? EntryAnalysis { get; set; }



        public string? ExitAnalysis { get; set; }



        public string? RiskAnalysis { get; set; }



        public string? PsychologyAnalysis { get; set; }

        // ==========================================
        // MISTAKE ANALYSIS
        // ==========================================


        public string? MistakesFound { get; set; }



        public string? RepeatedMistakes { get; set; }



        public string? RiskMistakes { get; set; }



        public string? PsychologyMistakes { get; set; }





        // ==========================================
        // AI SUGGESTIONS
        // ==========================================


        public string? ImprovementSuggestions { get; set; }



        public string? NextTradeAdvice { get; set; }



        public string? LearningPoints { get; set; }



        public string? ActionPlan { get; set; }





        // ==========================================
        // AI INFORMATION
        // ==========================================


        public string? AIModel { get; set; }



        public bool IsReviewed { get; set; }



        public DateTime? ReviewedDate { get; set; }



        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;



        public DateTime UpdatedAt { get; set; }
            = DateTime.UtcNow;



        // ==========================================
        // USER FEEDBACK
        // ==========================================


        public bool WasHelpful { get; set; }



        public string? UserFeedback { get; set; }



        // ==========================================
        // FINAL
        // ==========================================

    }
}