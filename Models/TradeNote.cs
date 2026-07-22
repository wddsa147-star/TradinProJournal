using System;

namespace TradinProJournal.Core.Models
{
    public class TradeNote
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int? TradeId { get; set; }
        public Trade? Trade { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string EmotionalState { get; set; } = string.Empty; // e.g., Calm, Anxious, Greedy, Disciplined
        
        // Psychology & Analytics properties
        public int MoodScore { get; set; } // e.g., 1 to 10
        public bool IsLessonLearned { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}