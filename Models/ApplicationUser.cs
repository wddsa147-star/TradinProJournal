using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TradinProJournal.Models
{
    public class ApplicationUser : IdentityUser
    {
        // ==================================================
        // PROFILE
        // ==================================================

        [StringLength(100)]
        public string? FullName { get; set; }


        [StringLength(500)]
        public string? ProfileImage { get; set; }



        // ==================================================
        // TRADING SETTINGS
        // ==================================================

        [StringLength(20)]
        public string Currency { get; set; } = "USD";


        public decimal DefaultRiskPercent { get; set; } = 1;



        // ==================================================
        // UI SETTINGS
        // ==================================================

        [StringLength(20)]
        public string PreferredTheme { get; set; } = "Dark";

// ==================================================
// PROFILE DETAILS
// ==================================================

[StringLength(100)]
public string? Country { get; set; }


[StringLength(100)]
public string? PreferredMarket { get; set; }

        // ==================================================
        // ACCOUNT INFO
        // ==================================================

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;


        public DateTime? LastLoginAt { get; set; }



        // ==================================================
        // RELATIONSHIPS
        // ==================================================

        public ICollection<Trade> Trades { get; set; }
            = new List<Trade>();


        public ICollection<Notification> Notifications { get; set; }
            = new List<Notification>();


        public UserSettings? UserSettings { get; set; }


        public ICollection<AIReview> AIReviews { get; set; }
            = new List<AIReview>();


    }
}