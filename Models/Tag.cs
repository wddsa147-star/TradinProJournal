using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Core.Models
{
    public class Tag
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string ColorCode { get; set; } = "#3b82f6"; // Default blue hex

        // Audit properties
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<TradeTag> TradeTags { get; set; } = new List<TradeTag>();
    }
}