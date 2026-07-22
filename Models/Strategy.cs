using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.Models
{
    public class Strategy
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "Day Trading";
        public bool IsActive { get; set; } = true;

        // Audit properties
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<Trade> Trades { get; set; } = new List<Trade>();
    }
}