using System;
using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Core.Models
{
    public class UserSettings
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required]
        [StringLength(10)]
        public string DefaultCurrency { get; set; } = "USD";

        [Range(0.1, 100)]
        public decimal DefaultRiskPercentage { get; set; } = 1.0m;

        [Required]
        [StringLength(20)]
        public string ThemeMode { get; set; } = "dark"; // dark theme default for TradeZella styling

        public bool EmailNotificationsEnabled { get; set; } = true;

        // Audit properties
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}