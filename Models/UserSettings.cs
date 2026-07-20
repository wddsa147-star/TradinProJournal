using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TradinProJournal.Models
{
    public class UserSettings
    {
        public int Id { get; set; }


        // ==================================================
        // USER
        // ==================================================

        [Required]
        public string UserId { get; set; } = string.Empty;



        // ==================================================
        // APPEARANCE
        // ==================================================

        [StringLength(20)]
        public string Theme { get; set; } = "Light";


        [StringLength(20)]
        public string Language { get; set; } = "English";



        // ==================================================
        // TRADING PREFERENCES
        // ==================================================

        [StringLength(20)]
        public string Currency { get; set; } = "USD";


        [StringLength(50)]
        public string TimeZone { get; set; } = "UTC";


        [StringLength(50)]
        public string DefaultMarket { get; set; } = "Forex";


        [StringLength(50)]
        public string DefaultAccount { get; set; } = string.Empty;



        // ==================================================
        // RISK MANAGEMENT
        // ==================================================

        [Column(TypeName = "decimal(18,2)")]
        public decimal DefaultRiskPercent { get; set; } = 1;


        [Column(TypeName = "decimal(18,2)")]
        public decimal DefaultAccountBalance { get; set; }



        public bool AutoCalculateRisk { get; set; } = true;



        // ==================================================
        // NOTIFICATIONS
        // ==================================================

        public bool EnableNotifications { get; set; } = true;


        public bool DailyReminder { get; set; } = true;


        public bool WeeklyReviewReminder { get; set; } = true;


        public bool TradeReviewReminder { get; set; } = true;



        // ==================================================
        // BACKUP SETTINGS
        // ==================================================

        public bool AutoBackup { get; set; } = false;


        public int BackupFrequencyDays { get; set; } = 7;



        [StringLength(500)]
        public string? BackupLocation { get; set; }



        // ==================================================
        // DISPLAY SETTINGS
        // ==================================================

        public bool ShowProfitLoss { get; set; } = true;


        public bool ShowCharts { get; set; } = true;


        public bool CompactView { get; set; } = false;



        // ==================================================
        // AUDIT
        // ==================================================

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        [Column(TypeName = "datetime2")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}