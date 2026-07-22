using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace TradinProJournal.Core.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public decimal InitialAccountBalance { get; set; }
        public string BaseCurrency { get; set; } = "USD";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Trade> Trades { get; set; } = new List<Trade>();
        public ICollection<Strategy> Strategies { get; set; } = new List<Strategy>();
        public ICollection<TradeNote> TradeNotes { get; set; } = new List<TradeNote>();
        public UserSettings? UserSettings { get; set; }
    }
}